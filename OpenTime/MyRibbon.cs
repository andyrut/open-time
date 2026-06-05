#region Using Directives
using OpenTime.Forms;
using Microsoft.Office.Interop.Outlook;
using Microsoft.Office.Interop.Word;
using Microsoft.Office.Tools.Ribbon;
using OpenTime.HelperClasses;
using OpenTime.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Application = Microsoft.Office.Interop.Outlook.Application;
using Exception = System.Exception;
using Table = Microsoft.Office.Interop.Word.Table;
// ReSharper disable LocalizableElement
#endregion

namespace OpenTime
{
    public partial class MyRibbon
    {
        #region Private Event Handlers
        private void calendarOpenTimeButton_Click(object sender, RibbonControlEventArgs e)
        {
            var app = Globals.ThisAddIn.Application;
            Explorer explorer = app.ActiveExplorer();
            dynamic editor = null;

            try
            {
                editor = explorer.ActiveInlineResponseWordEditor;
            }
            catch
            {
                // Ignored
            }

            GetOpenTime(e, editor);
        }

        private void msgOpenTimeButton_Click(object sender, RibbonControlEventArgs e)
        {
            var app = Globals.ThisAddIn.Application;
            var inspector = app.ActiveInspector();

            GetOpenTime(e, inspector.WordEditor);
        }

        private void mailOpenTimeButton_Click(object sender, RibbonControlEventArgs e)
        {
            var app = Globals.ThisAddIn.Application;
            var inspector = app.ActiveInspector();
            GetOpenTime(e, inspector.WordEditor);
        }
        #endregion

        #region Private Methods
        private void GetOpenTime(RibbonControlEventArgs e, dynamic editor)
        {
            try
            {
                var dlg = new OpenTimeForm();
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                Application app = Globals.ThisAddIn.Application;

                int meetingDurationMinutes = dlg.MeetingDurationMinutes;
                int businessDaysOut = dlg.DaysOut;
                string outputTimeZoneName = dlg.OutputTimeZoneName;

                GetStartAndCalendarDaysOut(businessDaysOut, out DateTime start, out int calendarDaysOut);
                List<string> selectedNames = GetSelectedNames(e, editor, app);

                const int intervalMinutes = 30;

                List<string> freeBusyStrings = GetFreeBusyStrings(app, start, selectedNames, intervalMinutes, calendarDaysOut);
                List<Slot> freeSlots = GetFreeSlots(meetingDurationMinutes, start, intervalMinutes, freeBusyStrings);
                freeSlots = ConvertTimeZones(outputTimeZoneName, freeSlots);
                string cleanOutputTimeZoneName = GetCleanOutputTimeZoneName(ref outputTimeZoneName);

                var report = new StringBuilder();
                string headerText = $"Here are {(selectedNames.Count == 1 ? "my" : "our")} available {meetingDurationMinutes}-minute meetings, subject to change. All in {cleanOutputTimeZoneName}.";
                report.AppendLine(headerText);

                if (freeSlots.Count == 0)
                    report.AppendLine("No free slots found");

                List<string> headers;
                List<List<string>> timeValuesByDay;
                GetHeadersAndTimeValues(start, freeSlots, report, out headers, out timeValuesByDay);

                if (editor != null)
                    AddOpenTimeToEditor(editor, headerText, headers, timeValuesByDay);
                else
                    AddOpenTimeToClipboard(report, headerText, headers, timeValuesByDay);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private static void GetHeadersAndTimeValues(DateTime start, List<Slot> freeSlots, StringBuilder report, out List<string> headerValues, out List<List<string>> timeValuesByDay)
        {
            DateTime curDay = start.AddDays(-1);

            headerValues = new List<string>();
            timeValuesByDay = new List<List<string>>();
            List<string> timeValues = null;

            foreach (var slot in freeSlots)
            {
                if (slot.Start.Date != curDay.Date)
                {
                    curDay = slot.Start;
                    report.AppendLine();
                    report.AppendLine($"{curDay:ddd, MMMM dd}");
                    headerValues.Add($"{curDay:ddd MMM dd}");
                    report.AppendLine("-------------------------------");

                    timeValues = new List<string>();
                    timeValuesByDay.Add(timeValues);
                }

                string time = $"{slot.Start:h:mm tt}";
                report.AppendLine(time);
                timeValues?.Add(time);
            }
        }

        private static string GetCleanOutputTimeZoneName(ref string outputTimeZoneName)
        {
            string cleanOutputTimeZoneName;

            switch (outputTimeZoneName)
            {
                case "Arizona Time":
                    cleanOutputTimeZoneName = outputTimeZoneName;
                    outputTimeZoneName = "US Mountain Standard Time";
                    break;
                default:
                    cleanOutputTimeZoneName = outputTimeZoneName.Replace(" Standard", string.Empty);
                    break;
            }

            return cleanOutputTimeZoneName;
        }

        private List<Slot> GetFreeSlots(int meetingDurationMinutes, DateTime start, int intervalMinutes, List<string> freeBusyStrings)
        {
            var freeSlots = new List<Slot>();

            int slotSize = meetingDurationMinutes / intervalMinutes;

            for (int i = 0; i < freeBusyStrings[0].Length - slotSize + 1; i++)
            {
                int first = i;
                var slotStrings = freeBusyStrings.Select(x => x.Substring(first, slotSize));
                var slotChars = slotStrings.SelectMany(x => x.ToCharArray());

                if (!slotChars.All(x => string.Equals(((int)OlBusyStatus.olFree).ToString(), x.ToString())))
                    continue;

                var slot = new Slot
                {
                    Start = start.AddMinutes(i * intervalMinutes),
                    End = start.AddMinutes(i * intervalMinutes + meetingDurationMinutes)
                };

                if (DuringWorkHours(slot) && DateTime.Now < slot.Start)
                    freeSlots.Add(slot);
            }

            return freeSlots;
        }

        private List<Slot> ConvertTimeZones(string outputTimeZoneName, List<Slot> freeSlots)
        {
            var outputTimeZone = TimeZoneInfo.FindSystemTimeZoneById(outputTimeZoneName);

            freeSlots.ForEach(x =>
            {
                x.Start = TimeZoneInfo.ConvertTime(x.Start, outputTimeZone);
                x.End = TimeZoneInfo.ConvertTime(x.End, outputTimeZone);
            });
            freeSlots = freeSlots.Where(x => DuringWorkHours(x)).ToList();
            return freeSlots;
        }

        private static void AddOpenTimeToClipboard(StringBuilder report, string headerText, List<string> headerValues, List<List<string>> timeValuesByDay)
        {
            var html = new StringBuilder();
            html.AppendLine($"<div style=\"font-family: Calibri; font-size: 11pt\">{headerText}</div><br/>");
            html.AppendLine("<table style=\"border: 1px solid #C0C0C0; font-family: Calibri; font-size: 11pt; border-collapse: collapse;\"><thead><tr>");

            foreach (string header in headerValues)
                html.AppendLine($"<th style=\"border: 1px solid #C0C0C0; background-color: #E5E5E5; padding: 2px; width: 100px; align: left\">{header}</th>");

            html.AppendLine("</tr></thead><tbody><tr>");

            foreach (var times in timeValuesByDay)
                html.AppendLine($"<td style=\"border: 1px solid #C0C0C0; vertical-align: top; padding: 5px; padding-bottom: 10px\">{string.Join("<br/>", times.ToArray())}");

            html.AppendLine("</tr></tbody></table>");

            ClipboardHelper.CopyToClipboard(html.ToString(), report.ToString());

            report.AppendLine();
            report.AppendLine("(This has been copied to the clipboard.)");
            MessageBox.Show(report.ToString(), "Common free times for selected calendars");
        }

        private static void AddOpenTimeToEditor(dynamic editor, string headerText, List<string> headerValues, List<List<string>> timeValuesByDay)
        {
            editor.Application.Selection.TypeText($"{headerText}{Environment.NewLine}{Environment.NewLine}");

            var table = (Table)editor.Application.Selection.Tables.Add(editor.Application.Selection.Range, 2, headerValues.Count);

            for (int i = 0; i < headerValues.Count; i++)
            {
                string header = headerValues[i];
                var times = timeValuesByDay[i];

                float cellWidth = 75f;

                table.Cell(1, i + 1).Range.InsertAfter(header);
                table.Cell(1, i + 1).Shading.Texture = WdTextureIndex.wdTexture10Percent;
                table.Cell(1, i + 1).Range.Font.Bold = 1;
                table.Cell(1, i + 1).Width = cellWidth;
                table.Cell(1, i + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                table.Cell(2, i + 1).Range.InsertAfter(string.Join(Environment.NewLine, times.ToArray()));
                table.Cell(2, i + 1).BottomPadding = 10f;
                table.Cell(2, i + 1).Width = cellWidth;
            }

            table.Borders.Enable = 1;
            table.Borders.OutsideColorIndex = table.Borders.InsideColorIndex = WdColorIndex.wdGray25;
            table.Range.Font.Size = 11f;
        }

        private static List<string> GetFreeBusyStrings(Application app, DateTime start, dynamic selectedNames, int intervalMinutes, int calendarDaysOut)
        {
            var freeBusyStrings = new List<string>();

            int freeBusyCharsUsed = calendarDaysOut * 24 * 60 / intervalMinutes;

            foreach (string name in selectedNames)
            {
                try
                {
                    var recipient = app.Session.CreateRecipient(name);
                    string freeBusyString = recipient.FreeBusy(start, intervalMinutes, true);
                    string str = freeBusyString.Length < freeBusyCharsUsed ? freeBusyString : freeBusyString.Substring(0, freeBusyCharsUsed);
                    freeBusyStrings.Add(str);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            return freeBusyStrings;
        }

        private static List<string> GetSelectedNames(RibbonControlEventArgs e, dynamic editor, Application app)
        {
            var selectedNames = new List<string>();

            if (editor == null)
            {
                var ctrl = e.Control;
                var explorer = (Explorer)ctrl.Context;

                if (explorer.NavigationPane.CurrentModule is CalendarModule calModule)
                {
                    foreach (NavigationGroup group in calModule.NavigationGroups)
                        foreach (NavigationFolder navigationFolder in group.NavigationFolders)
                        {
                            if (!navigationFolder.IsSelected)
                                continue;

                            selectedNames.Add(navigationFolder.DisplayName);
                        }
                }
            }

            if (selectedNames.Count > 0)
                selectedNames[0] = app.Session.CurrentUser.Name;
            else
                selectedNames.Add(app.Session.CurrentUser.Name);

            return selectedNames;
        }

        private static void GetStartAndCalendarDaysOut(int businessDaysOut, out DateTime start, out int calendarDaysOut)
        {
            DateTime now = DateTime.Now;
            start = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);

            calendarDaysOut = businessDaysOut;

            int d = 0;
            while (d < calendarDaysOut)
            {
                DateTime day = start.AddDays(d);
                if (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
                    calendarDaysOut++;
                d++;
            }
        }

        private bool DuringWorkHours(Slot slot, int workStartHour = 8, int workEndHour = 17)
        {
            DateTime startWork = new DateTime(slot.Start.Year, slot.Start.Month, slot.Start.Day, workStartHour, 0, 0);
            DateTime endWork = new DateTime(slot.Start.Year, slot.Start.Month, slot.Start.Day, workEndHour, 0, 0);
            return startWork <= slot.Start && slot.End <= endWork && slot.Start.DayOfWeek != DayOfWeek.Saturday && slot.Start.DayOfWeek != DayOfWeek.Sunday;
        }
        #endregion
    }
}
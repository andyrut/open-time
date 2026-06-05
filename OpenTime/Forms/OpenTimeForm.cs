#region Using Directives
using System;
using System.Windows.Forms;
#endregion

namespace OpenTime.Forms
{
    public partial class OpenTimeForm : Form
    {
        public int DaysOut => int.Parse((string)daysOutComboBox.SelectedItem);

        public int MeetingDurationMinutes => int.Parse((string)meetingDurationComboBox.SelectedItem);

        public string OutputTimeZoneName => (string)outputTimeZoneComboBox.SelectedItem;

        public OpenTimeForm()
        {
            InitializeComponent();
        }

        private void OpenTimeForm_Load(object sender, EventArgs e)
        {
            daysOutComboBox.SelectedItem = "5";
            meetingDurationComboBox.SelectedItem = "30";
            outputTimeZoneComboBox.SelectedItem = "Central Standard Time";
        }
    }
}

namespace OpenTime
{
    partial class MyRibbon : Microsoft.Office.Tools.Ribbon.RibbonBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        public MyRibbon()
            : base(Globals.Factory.GetRibbonFactory())
        {
            InitializeComponent();
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.openTimeTab = this.Factory.CreateRibbonTab();
            this.openTimeGroup = this.Factory.CreateRibbonGroup();
            this.calendarOpenTimeButton = this.Factory.CreateRibbonButton();
            this.msgOpenTimeTab = this.Factory.CreateRibbonTab();
            this.msgOpenTimeGroup = this.Factory.CreateRibbonGroup();
            this.msgOpenTimeButton = this.Factory.CreateRibbonButton();
            this.TabComposeTools = this.Factory.CreateRibbonTab();
            this.mailOpenTimeGroup = this.Factory.CreateRibbonGroup();
            this.mailOpenTimeButton = this.Factory.CreateRibbonButton();
            this.openTimeTab.SuspendLayout();
            this.openTimeGroup.SuspendLayout();
            this.msgOpenTimeTab.SuspendLayout();
            this.msgOpenTimeGroup.SuspendLayout();
            this.TabComposeTools.SuspendLayout();
            this.mailOpenTimeGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // openTimeTab
            // 
            this.openTimeTab.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
            this.openTimeTab.ControlId.OfficeId = "TabCalendar";
            this.openTimeTab.Groups.Add(this.openTimeGroup);
            this.openTimeTab.Label = "TabCalendar";
            this.openTimeTab.Name = "openTimeTab";
            // 
            // openTimeGroup
            // 
            this.openTimeGroup.Items.Add(this.calendarOpenTimeButton);
            this.openTimeGroup.Label = "OpenTime";
            this.openTimeGroup.Name = "openTimeGroup";
            // 
            // calendarOpenTimeButton
            // 
            this.calendarOpenTimeButton.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.calendarOpenTimeButton.Label = "OpenTime";
            this.calendarOpenTimeButton.Name = "calendarOpenTimeButton";
            this.calendarOpenTimeButton.OfficeImageId = "DateAndTimeInsert";
            this.calendarOpenTimeButton.ShowImage = true;
            this.calendarOpenTimeButton.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.calendarOpenTimeButton_Click);
            // 
            // msgOpenTimeTab
            // 
            this.msgOpenTimeTab.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
            this.msgOpenTimeTab.ControlId.OfficeId = "TabNewMailMessage";
            this.msgOpenTimeTab.Groups.Add(this.msgOpenTimeGroup);
            this.msgOpenTimeTab.Label = "TabNewMailMessage";
            this.msgOpenTimeTab.Name = "msgOpenTimeTab";
            // 
            // msgOpenTimeGroup
            // 
            this.msgOpenTimeGroup.Items.Add(this.msgOpenTimeButton);
            this.msgOpenTimeGroup.Label = "Free Time";
            this.msgOpenTimeGroup.Name = "msgOpenTimeGroup";
            // 
            // msgOpenTimeButton
            // 
            this.msgOpenTimeButton.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.msgOpenTimeButton.Label = "Free Time";
            this.msgOpenTimeButton.Name = "msgOpenTimeButton";
            this.msgOpenTimeButton.OfficeImageId = "DateAndTimeInsert";
            this.msgOpenTimeButton.ShowImage = true;
            this.msgOpenTimeButton.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.msgOpenTimeButton_Click);
            // 
            // TabComposeTools
            // 
            this.TabComposeTools.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
            this.TabComposeTools.ControlId.OfficeId = "TabComposeTools";
            this.TabComposeTools.Groups.Add(this.mailOpenTimeGroup);
            this.TabComposeTools.Label = "TabComposeTools";
            this.TabComposeTools.Name = "TabComposeTools";
            // 
            // mailOpenTimeGroup
            // 
            this.mailOpenTimeGroup.Items.Add(this.mailOpenTimeButton);
            this.mailOpenTimeGroup.Label = "OpenTime";
            this.mailOpenTimeGroup.Name = "mailOpenTimeGroup";
            // 
            // mailOpenTimeButton
            // 
            this.mailOpenTimeButton.ControlSize = Microsoft.Office.Core.RibbonControlSize.RibbonControlSizeLarge;
            this.mailOpenTimeButton.Label = "OpenTime";
            this.mailOpenTimeButton.Name = "mailOpenTimeButton";
            this.mailOpenTimeButton.OfficeImageId = "DateAndTimeInsert";
            this.mailOpenTimeButton.ShowImage = true;
            this.mailOpenTimeButton.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.mailOpenTimeButton_Click);
            // 
            // MyRibbon
            // 
            this.Name = "MyRibbon";
            this.RibbonType = "Microsoft.Outlook.Explorer, Microsoft.Outlook.Mail.Compose, Microsoft.Outlook.Mail.Read";
            this.Tabs.Add(this.openTimeTab);
            this.Tabs.Add(this.msgOpenTimeTab);
            this.Tabs.Add(this.TabComposeTools);
            this.openTimeTab.ResumeLayout(false);
            this.openTimeTab.PerformLayout();
            this.openTimeGroup.ResumeLayout(false);
            this.openTimeGroup.PerformLayout();
            this.msgOpenTimeTab.ResumeLayout(false);
            this.msgOpenTimeTab.PerformLayout();
            this.msgOpenTimeGroup.ResumeLayout(false);
            this.msgOpenTimeGroup.PerformLayout();
            this.TabComposeTools.ResumeLayout(false);
            this.TabComposeTools.PerformLayout();
            this.mailOpenTimeGroup.ResumeLayout(false);
            this.mailOpenTimeGroup.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal Microsoft.Office.Tools.Ribbon.RibbonTab openTimeTab;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup openTimeGroup;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton calendarOpenTimeButton;
        private Microsoft.Office.Tools.Ribbon.RibbonTab msgOpenTimeTab;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup msgOpenTimeGroup;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton msgOpenTimeButton;
        private Microsoft.Office.Tools.Ribbon.RibbonTab TabComposeTools;
        internal Microsoft.Office.Tools.Ribbon.RibbonGroup mailOpenTimeGroup;
        internal Microsoft.Office.Tools.Ribbon.RibbonButton mailOpenTimeButton;
    }

    partial class ThisRibbonCollection
    {
        internal MyRibbon MyRibbon
        {
            get { return this.GetRibbon<MyRibbon>(); }
        }
    }
}

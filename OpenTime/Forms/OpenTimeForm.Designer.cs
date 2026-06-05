namespace OpenTime.Forms
{
    partial class OpenTimeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.daysOutComboBox = new System.Windows.Forms.ComboBox();
            this.meetingDurationComboBox = new System.Windows.Forms.ComboBox();
            this.businessDaysLabel = new System.Windows.Forms.Label();
            this.minutesLabel = new System.Windows.Forms.Label();
            this.okButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.outputTimeZoneComboBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Days Out:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Meeting Duration:";
            // 
            // daysOutComboBox
            // 
            this.daysOutComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.daysOutComboBox.FormattingEnabled = true;
            this.daysOutComboBox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30"});
            this.daysOutComboBox.Location = new System.Drawing.Point(117, 10);
            this.daysOutComboBox.Name = "daysOutComboBox";
            this.daysOutComboBox.Size = new System.Drawing.Size(70, 21);
            this.daysOutComboBox.TabIndex = 0;
            // 
            // meetingDurationComboBox
            // 
            this.meetingDurationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.meetingDurationComboBox.FormattingEnabled = true;
            this.meetingDurationComboBox.Items.AddRange(new object[] {
            "30",
            "60",
            "90",
            "120"});
            this.meetingDurationComboBox.Location = new System.Drawing.Point(117, 37);
            this.meetingDurationComboBox.Name = "meetingDurationComboBox";
            this.meetingDurationComboBox.Size = new System.Drawing.Size(70, 21);
            this.meetingDurationComboBox.TabIndex = 1;
            // 
            // businessDaysLabel
            // 
            this.businessDaysLabel.AutoSize = true;
            this.businessDaysLabel.Location = new System.Drawing.Point(193, 13);
            this.businessDaysLabel.Name = "businessDaysLabel";
            this.businessDaysLabel.Size = new System.Drawing.Size(73, 13);
            this.businessDaysLabel.TabIndex = 4;
            this.businessDaysLabel.Text = "business days";
            // 
            // minutesLabel
            // 
            this.minutesLabel.AutoSize = true;
            this.minutesLabel.Location = new System.Drawing.Point(193, 40);
            this.minutesLabel.Name = "minutesLabel";
            this.minutesLabel.Size = new System.Drawing.Size(43, 13);
            this.minutesLabel.TabIndex = 5;
            this.minutesLabel.Text = "minutes";
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(186, 96);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 3;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Output Time Zone:";
            // 
            // outputTimeZoneComboBox
            // 
            this.outputTimeZoneComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.outputTimeZoneComboBox.FormattingEnabled = true;
            this.outputTimeZoneComboBox.Items.AddRange(new object[] {
            "Alaskan Standard Time",
            "Pacific Standard Time",
            "Arizona Time",
            "Mountain Standard Time",
            "Central Standard Time",
            "Eastern Standard Time",
            "GMT Standard Time",
            });
            this.outputTimeZoneComboBox.Location = new System.Drawing.Point(117, 65);
            this.outputTimeZoneComboBox.Name = "outputTimeZoneComboBox";
            this.outputTimeZoneComboBox.Size = new System.Drawing.Size(144, 21);
            this.outputTimeZoneComboBox.TabIndex = 2;
            // 
            // OpenTimeForm
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(273, 131);
            this.Controls.Add(this.outputTimeZoneComboBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.minutesLabel);
            this.Controls.Add(this.businessDaysLabel);
            this.Controls.Add(this.meetingDurationComboBox);
            this.Controls.Add(this.daysOutComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OpenTimeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "OpenTime";
            this.Load += new System.EventHandler(this.OpenTimeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox daysOutComboBox;
        private System.Windows.Forms.ComboBox meetingDurationComboBox;
        private System.Windows.Forms.Label businessDaysLabel;
        private System.Windows.Forms.Label minutesLabel;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox outputTimeZoneComboBox;
    }
}
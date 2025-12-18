namespace ManteHosApp
{
    partial class ReviewIncidentForm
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
            this.incidentsListBox = new System.Windows.Forms.ListBox();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Department = new System.Windows.Forms.Label();
            this.acceptButton = new System.Windows.Forms.RadioButton();
            this.rejectButton = new System.Windows.Forms.RadioButton();
            this.priorityComboBox = new System.Windows.Forms.ComboBox();
            this.areaComboBox = new System.Windows.Forms.ComboBox();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.departmentTextBox = new System.Windows.Forms.TextBox();
            this.dateTextBox = new System.Windows.Forms.TextBox();
            this.rejectionReasonTextBox = new System.Windows.Forms.TextBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.reviewIncidentLabel = new System.Windows.Forms.Label();
            this.areaLabel = new System.Windows.Forms.Label();
            this.priorityLevelLabel = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.rejectionReasonLabel = new System.Windows.Forms.Label();
            this.incidentIdLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // incidentsListBox
            // 
            this.incidentsListBox.FormattingEnabled = true;
            this.incidentsListBox.Location = new System.Drawing.Point(235, 80);
            this.incidentsListBox.Name = "incidentsListBox";
            this.incidentsListBox.Size = new System.Drawing.Size(107, 95);
            this.incidentsListBox.TabIndex = 0;
            this.incidentsListBox.SelectedIndexChanged += new System.EventHandler(this.incidentsListBox_SelectedIndexChanged);
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.BackColor = System.Drawing.Color.Transparent;
            this.descriptionLabel.Location = new System.Drawing.Point(413, 80);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Description";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(443, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Date";
            // 
            // Department
            // 
            this.Department.AutoSize = true;
            this.Department.BackColor = System.Drawing.Color.Transparent;
            this.Department.Location = new System.Drawing.Point(411, 158);
            this.Department.Name = "Department";
            this.Department.Size = new System.Drawing.Size(62, 13);
            this.Department.TabIndex = 3;
            this.Department.Text = "Department";
            // 
            // acceptButton
            // 
            this.acceptButton.AutoSize = true;
            this.acceptButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.acceptButton.Location = new System.Drawing.Point(292, 285);
            this.acceptButton.Name = "acceptButton";
            this.acceptButton.Size = new System.Drawing.Size(59, 17);
            this.acceptButton.TabIndex = 4;
            this.acceptButton.TabStop = true;
            this.acceptButton.Text = "Accept";
            this.acceptButton.UseVisualStyleBackColor = false;
            this.acceptButton.CheckedChanged += new System.EventHandler(this.acceptButton_CheckedChanged);
            // 
            // rejectButton
            // 
            this.rejectButton.AutoSize = true;
            this.rejectButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.rejectButton.Location = new System.Drawing.Point(442, 285);
            this.rejectButton.Name = "rejectButton";
            this.rejectButton.Size = new System.Drawing.Size(56, 17);
            this.rejectButton.TabIndex = 5;
            this.rejectButton.TabStop = true;
            this.rejectButton.Text = "Reject";
            this.rejectButton.UseVisualStyleBackColor = false;
            this.rejectButton.CheckedChanged += new System.EventHandler(this.rejectButton_CheckedChanged);
            // 
            // priorityComboBox
            // 
            this.priorityComboBox.FormattingEnabled = true;
            this.priorityComboBox.Location = new System.Drawing.Point(479, 226);
            this.priorityComboBox.Name = "priorityComboBox";
            this.priorityComboBox.Size = new System.Drawing.Size(121, 21);
            this.priorityComboBox.TabIndex = 7;
            this.priorityComboBox.SelectedIndexChanged += new System.EventHandler(this.priorityComboBox_SelectedIndexChanged_1);
            // 
            // areaComboBox
            // 
            this.areaComboBox.FormattingEnabled = true;
            this.areaComboBox.Location = new System.Drawing.Point(221, 226);
            this.areaComboBox.Name = "areaComboBox";
            this.areaComboBox.Size = new System.Drawing.Size(121, 21);
            this.areaComboBox.TabIndex = 8;
            this.areaComboBox.SelectedIndexChanged += new System.EventHandler(this.areaComboBox_SelectedIndexChanged);
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.Location = new System.Drawing.Point(479, 80);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(100, 20);
            this.descriptionTextBox.TabIndex = 9;
            // 
            // departmentTextBox
            // 
            this.departmentTextBox.Location = new System.Drawing.Point(479, 155);
            this.departmentTextBox.Name = "departmentTextBox";
            this.departmentTextBox.Size = new System.Drawing.Size(100, 20);
            this.departmentTextBox.TabIndex = 10;
            // 
            // dateTextBox
            // 
            this.dateTextBox.Location = new System.Drawing.Point(479, 117);
            this.dateTextBox.Name = "dateTextBox";
            this.dateTextBox.Size = new System.Drawing.Size(100, 20);
            this.dateTextBox.TabIndex = 11;
            // 
            // rejectionReasonTextBox
            // 
            this.rejectionReasonTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.rejectionReasonTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rejectionReasonTextBox.Location = new System.Drawing.Point(511, 307);
            this.rejectionReasonTextBox.Name = "rejectionReasonTextBox";
            this.rejectionReasonTextBox.Size = new System.Drawing.Size(100, 13);
            this.rejectionReasonTextBox.TabIndex = 12;
            this.rejectionReasonTextBox.TextChanged += new System.EventHandler(this.rejectionReasonTextBox_TextChanged);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(677, 327);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(75, 23);
            this.saveButton.TabIndex = 13;
            this.saveButton.Text = "Save";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // reviewIncidentLabel
            // 
            this.reviewIncidentLabel.AutoSize = true;
            this.reviewIncidentLabel.BackColor = System.Drawing.Color.LightGray;
            this.reviewIncidentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.reviewIncidentLabel.Location = new System.Drawing.Point(353, 26);
            this.reviewIncidentLabel.Name = "reviewIncidentLabel";
            this.reviewIncidentLabel.Size = new System.Drawing.Size(101, 15);
            this.reviewIncidentLabel.TabIndex = 14;
            this.reviewIncidentLabel.Text = "Review an Incident";
            // 
            // areaLabel
            // 
            this.areaLabel.AutoSize = true;
            this.areaLabel.BackColor = System.Drawing.Color.Transparent;
            this.areaLabel.Location = new System.Drawing.Point(135, 229);
            this.areaLabel.Name = "areaLabel";
            this.areaLabel.Size = new System.Drawing.Size(80, 13);
            this.areaLabel.TabIndex = 15;
            this.areaLabel.Text = "Select an Area:";
            // 
            // priorityLevelLabel
            // 
            this.priorityLevelLabel.AutoSize = true;
            this.priorityLevelLabel.BackColor = System.Drawing.Color.Transparent;
            this.priorityLevelLabel.Location = new System.Drawing.Point(361, 229);
            this.priorityLevelLabel.Name = "priorityLevelLabel";
            this.priorityLevelLabel.Size = new System.Drawing.Size(112, 13);
            this.priorityLevelLabel.TabIndex = 16;
            this.priorityLevelLabel.Text = "Select a Priority Level:";
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(46, 327);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 17;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // rejectionReasonLabel
            // 
            this.rejectionReasonLabel.AutoSize = true;
            this.rejectionReasonLabel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.rejectionReasonLabel.Location = new System.Drawing.Point(451, 307);
            this.rejectionReasonLabel.Name = "rejectionReasonLabel";
            this.rejectionReasonLabel.Size = new System.Drawing.Size(47, 13);
            this.rejectionReasonLabel.TabIndex = 18;
            this.rejectionReasonLabel.Text = "Reason:";
            // 
            // incidentIdLabel
            // 
            this.incidentIdLabel.AutoSize = true;
            this.incidentIdLabel.BackColor = System.Drawing.Color.Transparent;
            this.incidentIdLabel.Location = new System.Drawing.Point(232, 64);
            this.incidentIdLabel.Name = "incidentIdLabel";
            this.incidentIdLabel.Size = new System.Drawing.Size(110, 13);
            this.incidentIdLabel.TabIndex = 19;
            this.incidentIdLabel.Text = "Select an Incident ID:";
            // 
            // ReviewIncidentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.incidentIdLabel);
            this.Controls.Add(this.rejectionReasonLabel);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.priorityLevelLabel);
            this.Controls.Add(this.areaLabel);
            this.Controls.Add(this.reviewIncidentLabel);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.rejectionReasonTextBox);
            this.Controls.Add(this.dateTextBox);
            this.Controls.Add(this.departmentTextBox);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(this.areaComboBox);
            this.Controls.Add(this.priorityComboBox);
            this.Controls.Add(this.rejectButton);
            this.Controls.Add(this.acceptButton);
            this.Controls.Add(this.Department);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.incidentsListBox);
            this.Name = "ReviewIncidentForm";
            this.Text = "ReviewIncidentForm";
            this.Load += new System.EventHandler(this.ReviewIncidentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox incidentsListBox;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Department;
        private System.Windows.Forms.RadioButton acceptButton;
        private System.Windows.Forms.RadioButton rejectButton;
        private System.Windows.Forms.ComboBox priorityComboBox;
        private System.Windows.Forms.ComboBox areaComboBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.TextBox departmentTextBox;
        private System.Windows.Forms.TextBox dateTextBox;
        private System.Windows.Forms.TextBox rejectionReasonTextBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Label reviewIncidentLabel;
        private System.Windows.Forms.Label areaLabel;
        private System.Windows.Forms.Label priorityLevelLabel;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label rejectionReasonLabel;
        private System.Windows.Forms.Label incidentIdLabel;
    }
}
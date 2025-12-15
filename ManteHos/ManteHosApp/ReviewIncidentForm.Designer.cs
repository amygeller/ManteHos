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
            this.areaTextBox = new System.Windows.Forms.TextBox();
            this.priorityComboBox = new System.Windows.Forms.ComboBox();
            this.areaComboBox = new System.Windows.Forms.ComboBox();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.departmentTextBox = new System.Windows.Forms.TextBox();
            this.dateTextBox = new System.Windows.Forms.TextBox();
            this.rejectionReasonTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // incidentsListBox
            // 
            this.incidentsListBox.FormattingEnabled = true;
            this.incidentsListBox.Location = new System.Drawing.Point(435, 162);
            this.incidentsListBox.Name = "incidentsListBox";
            this.incidentsListBox.Size = new System.Drawing.Size(120, 95);
            this.incidentsListBox.TabIndex = 0;
            this.incidentsListBox.SelectedIndexChanged += new System.EventHandler(this.incidentsListBox_SelectedIndexChanged);
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(274, 162);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "Description";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(251, 221);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Date";
            // 
            // Department
            // 
            this.Department.AutoSize = true;
            this.Department.Location = new System.Drawing.Point(298, 263);
            this.Department.Name = "Department";
            this.Department.Size = new System.Drawing.Size(62, 13);
            this.Department.TabIndex = 3;
            this.Department.Text = "Department";
            // 
            // acceptButton
            // 
            this.acceptButton.AutoSize = true;
            this.acceptButton.Location = new System.Drawing.Point(455, 308);
            this.acceptButton.Name = "acceptButton";
            this.acceptButton.Size = new System.Drawing.Size(59, 17);
            this.acceptButton.TabIndex = 4;
            this.acceptButton.TabStop = true;
            this.acceptButton.Text = "Accept";
            this.acceptButton.UseVisualStyleBackColor = true;
            this.acceptButton.CheckedChanged += new System.EventHandler(this.acceptButton_CheckedChanged);
            // 
            // rejectButton
            // 
            this.rejectButton.AutoSize = true;
            this.rejectButton.Location = new System.Drawing.Point(274, 308);
            this.rejectButton.Name = "rejectButton";
            this.rejectButton.Size = new System.Drawing.Size(56, 17);
            this.rejectButton.TabIndex = 5;
            this.rejectButton.TabStop = true;
            this.rejectButton.Text = "Reject";
            this.rejectButton.UseVisualStyleBackColor = true;
            // 
            // areaTextBox
            // 
            this.areaTextBox.Location = new System.Drawing.Point(653, 221);
            this.areaTextBox.Name = "areaTextBox";
            this.areaTextBox.Size = new System.Drawing.Size(100, 20);
            this.areaTextBox.TabIndex = 6;
            this.areaTextBox.Text = "area";
            // 
            // priorityComboBox
            // 
            this.priorityComboBox.FormattingEnabled = true;
            this.priorityComboBox.Location = new System.Drawing.Point(386, 61);
            this.priorityComboBox.Name = "priorityComboBox";
            this.priorityComboBox.Size = new System.Drawing.Size(121, 21);
            this.priorityComboBox.TabIndex = 7;
            // 
            // areaComboBox
            // 
            this.areaComboBox.FormattingEnabled = true;
            this.areaComboBox.Location = new System.Drawing.Point(230, 81);
            this.areaComboBox.Name = "areaComboBox";
            this.areaComboBox.Size = new System.Drawing.Size(121, 21);
            this.areaComboBox.TabIndex = 8;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.Location = new System.Drawing.Point(315, 178);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(100, 20);
            this.descriptionTextBox.TabIndex = 9;
            // 
            // departmentTextBox
            // 
            this.departmentTextBox.Location = new System.Drawing.Point(366, 263);
            this.departmentTextBox.Name = "departmentTextBox";
            this.departmentTextBox.Size = new System.Drawing.Size(100, 20);
            this.departmentTextBox.TabIndex = 10;
            // 
            // dateTextBox
            // 
            this.dateTextBox.Location = new System.Drawing.Point(301, 221);
            this.dateTextBox.Name = "dateTextBox";
            this.dateTextBox.Size = new System.Drawing.Size(100, 20);
            this.dateTextBox.TabIndex = 11;
            // 
            // rejectionReasonTextBox
            // 
            this.rejectionReasonTextBox.Location = new System.Drawing.Point(653, 295);
            this.rejectionReasonTextBox.Name = "rejectionReasonTextBox";
            this.rejectionReasonTextBox.Size = new System.Drawing.Size(100, 20);
            this.rejectionReasonTextBox.TabIndex = 12;
            this.rejectionReasonTextBox.Text = "Rejection Reason:";
            // 
            // ReviewIncidentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rejectionReasonTextBox);
            this.Controls.Add(this.dateTextBox);
            this.Controls.Add(this.departmentTextBox);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(this.areaComboBox);
            this.Controls.Add(this.priorityComboBox);
            this.Controls.Add(this.areaTextBox);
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
        private System.Windows.Forms.TextBox areaTextBox;
        private System.Windows.Forms.ComboBox priorityComboBox;
        private System.Windows.Forms.ComboBox areaComboBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.TextBox departmentTextBox;
        private System.Windows.Forms.TextBox dateTextBox;
        private System.Windows.Forms.TextBox rejectionReasonTextBox;
    }
}
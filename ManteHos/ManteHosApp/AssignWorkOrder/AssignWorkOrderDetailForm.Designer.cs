namespace ManteHosApp
{
    partial class AssignWorkOrderDetailForm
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
            this.incidentGroupBox = new System.Windows.Forms.GroupBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.priorityLabel = new System.Windows.Forms.Label();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.departmentLabel = new System.Windows.Forms.Label();
            this.reportDateLabel = new System.Windows.Forms.Label();
            this.incidentIdLabel = new System.Windows.Forms.Label();
            this.workOrderGroupBox = new System.Windows.Forms.GroupBox();
            this.repairReportTextBox = new System.Windows.Forms.TextBox();
            this.repairReportLabel = new System.Windows.Forms.Label();
            this.endDateLabel = new System.Windows.Forms.Label();
            this.startDateLabel = new System.Windows.Forms.Label();
            this.workOrderIdLabel = new System.Windows.Forms.Label();
            this.assignedOperatorsGroupBox = new System.Windows.Forms.GroupBox();
            this.assignedOperatorsListBox = new System.Windows.Forms.ListBox();
            this.availableOperatorsGroupBox = new System.Windows.Forms.GroupBox();
            this.availableOperatorsListBox = new System.Windows.Forms.ListBox();
            this.backButton = new System.Windows.Forms.Button();
            this.createWorkOrderButton = new System.Windows.Forms.Button();
            this.completeWorkOrderButton = new System.Windows.Forms.Button();
            this.incidentGroupBox.SuspendLayout();
            this.workOrderGroupBox.SuspendLayout();
            this.assignedOperatorsGroupBox.SuspendLayout();
            this.availableOperatorsGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // incidentGroupBox
            // 
            this.incidentGroupBox.Controls.Add(this.statusLabel);
            this.incidentGroupBox.Controls.Add(this.priorityLabel);
            this.incidentGroupBox.Controls.Add(this.descriptionTextBox);
            this.incidentGroupBox.Controls.Add(this.descriptionLabel);
            this.incidentGroupBox.Controls.Add(this.departmentLabel);
            this.incidentGroupBox.Controls.Add(this.reportDateLabel);
            this.incidentGroupBox.Controls.Add(this.incidentIdLabel);
            this.incidentGroupBox.Location = new System.Drawing.Point(12, 12);
            this.incidentGroupBox.Name = "incidentGroupBox";
            this.incidentGroupBox.Size = new System.Drawing.Size(760, 150);
            this.incidentGroupBox.TabIndex = 0;
            this.incidentGroupBox.TabStop = false;
            this.incidentGroupBox.Text = "Incident Information";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(400, 60);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(40, 13);
            this.statusLabel.TabIndex = 6;
            this.statusLabel.Text = "Status:";
            // 
            // priorityLabel
            // 
            this.priorityLabel.AutoSize = true;
            this.priorityLabel.Location = new System.Drawing.Point(400, 35);
            this.priorityLabel.Name = "priorityLabel";
            this.priorityLabel.Size = new System.Drawing.Size(41, 13);
            this.priorityLabel.TabIndex = 5;
            this.priorityLabel.Text = "Priority:";
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.Location = new System.Drawing.Point(85, 85);
            this.descriptionTextBox.Multiline = true;
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.ReadOnly = true;
            this.descriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.descriptionTextBox.Size = new System.Drawing.Size(650, 50);
            this.descriptionTextBox.TabIndex = 4;
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(15, 88);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(63, 13);
            this.descriptionLabel.TabIndex = 3;
            this.descriptionLabel.Text = "Description:";
            // 
            // departmentLabel
            // 
            this.departmentLabel.AutoSize = true;
            this.departmentLabel.Location = new System.Drawing.Point(15, 60);
            this.departmentLabel.Name = "departmentLabel";
            this.departmentLabel.Size = new System.Drawing.Size(65, 13);
            this.departmentLabel.TabIndex = 2;
            this.departmentLabel.Text = "Department:";
            // 
            // reportDateLabel
            // 
            this.reportDateLabel.AutoSize = true;
            this.reportDateLabel.Location = new System.Drawing.Point(15, 35);
            this.reportDateLabel.Name = "reportDateLabel";
            this.reportDateLabel.Size = new System.Drawing.Size(68, 13);
            this.reportDateLabel.TabIndex = 1;
            this.reportDateLabel.Text = "Report Date:";
            // 
            // incidentIdLabel
            // 
            this.incidentIdLabel.AutoSize = true;
            this.incidentIdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.incidentIdLabel.Location = new System.Drawing.Point(15, 20);
            this.incidentIdLabel.Name = "incidentIdLabel";
            this.incidentIdLabel.Size = new System.Drawing.Size(24, 13);
            this.incidentIdLabel.TabIndex = 0;
            this.incidentIdLabel.Text = "ID:";
            // 
            // workOrderGroupBox
            // 
            this.workOrderGroupBox.Controls.Add(this.repairReportTextBox);
            this.workOrderGroupBox.Controls.Add(this.createWorkOrderButton);
            this.workOrderGroupBox.Controls.Add(this.repairReportLabel);
            this.workOrderGroupBox.Controls.Add(this.endDateLabel);
            this.workOrderGroupBox.Controls.Add(this.startDateLabel);
            this.workOrderGroupBox.Controls.Add(this.workOrderIdLabel);
            this.workOrderGroupBox.Location = new System.Drawing.Point(12, 168);
            this.workOrderGroupBox.Name = "workOrderGroupBox";
            this.workOrderGroupBox.Size = new System.Drawing.Size(760, 120);
            this.workOrderGroupBox.TabIndex = 1;
            this.workOrderGroupBox.TabStop = false;
            this.workOrderGroupBox.Text = "Work Order Information";
            // 
            // repairReportTextBox
            // 
            this.repairReportTextBox.Location = new System.Drawing.Point(100, 75);
            this.repairReportTextBox.Multiline = true;
            this.repairReportTextBox.Name = "repairReportTextBox";
            this.repairReportTextBox.ReadOnly = true;
            this.repairReportTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.repairReportTextBox.Size = new System.Drawing.Size(650, 35);
            this.repairReportTextBox.TabIndex = 4;
            // 
            // repairReportLabel
            // 
            this.repairReportLabel.AutoSize = true;
            this.repairReportLabel.Location = new System.Drawing.Point(15, 78);
            this.repairReportLabel.Name = "repairReportLabel";
            this.repairReportLabel.Size = new System.Drawing.Size(76, 13);
            this.repairReportLabel.TabIndex = 3;
            this.repairReportLabel.Text = "Repair Report:";
            // 
            // endDateLabel
            // 
            this.endDateLabel.AutoSize = true;
            this.endDateLabel.Location = new System.Drawing.Point(400, 50);
            this.endDateLabel.Name = "endDateLabel";
            this.endDateLabel.Size = new System.Drawing.Size(55, 13);
            this.endDateLabel.TabIndex = 2;
            this.endDateLabel.Text = "End Date:";
            // 
            // startDateLabel
            // 
            this.startDateLabel.AutoSize = true;
            this.startDateLabel.Location = new System.Drawing.Point(15, 50);
            this.startDateLabel.Name = "startDateLabel";
            this.startDateLabel.Size = new System.Drawing.Size(58, 13);
            this.startDateLabel.TabIndex = 1;
            this.startDateLabel.Text = "Start Date:";
            // 
            // workOrderIdLabel
            // 
            this.workOrderIdLabel.AutoSize = true;
            this.workOrderIdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.workOrderIdLabel.Location = new System.Drawing.Point(15, 25);
            this.workOrderIdLabel.Name = "workOrderIdLabel";
            this.workOrderIdLabel.Size = new System.Drawing.Size(93, 13);
            this.workOrderIdLabel.TabIndex = 0;
            this.workOrderIdLabel.Text = "Work Order ID:";
            // 
            // assignedOperatorsGroupBox
            // 
            this.assignedOperatorsGroupBox.Controls.Add(this.assignedOperatorsListBox);
            this.assignedOperatorsGroupBox.Location = new System.Drawing.Point(12, 294);
            this.assignedOperatorsGroupBox.Name = "assignedOperatorsGroupBox";
            this.assignedOperatorsGroupBox.Size = new System.Drawing.Size(375, 200);
            this.assignedOperatorsGroupBox.TabIndex = 2;
            this.assignedOperatorsGroupBox.TabStop = false;
            this.assignedOperatorsGroupBox.Text = "Assigned Operators";
            // 
            // assignedOperatorsListBox
            // 
            this.assignedOperatorsListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.assignedOperatorsListBox.FormattingEnabled = true;
            this.assignedOperatorsListBox.Location = new System.Drawing.Point(3, 16);
            this.assignedOperatorsListBox.Name = "assignedOperatorsListBox";
            this.assignedOperatorsListBox.Size = new System.Drawing.Size(369, 181);
            this.assignedOperatorsListBox.TabIndex = 0;
            this.assignedOperatorsListBox.DoubleClick += new System.EventHandler(this.AssignedOperatorsListBox_DoubleClick);
            // 
            // availableOperatorsGroupBox
            // 
            this.availableOperatorsGroupBox.Controls.Add(this.availableOperatorsListBox);
            this.availableOperatorsGroupBox.Location = new System.Drawing.Point(397, 294);
            this.availableOperatorsGroupBox.Name = "availableOperatorsGroupBox";
            this.availableOperatorsGroupBox.Size = new System.Drawing.Size(375, 200);
            this.availableOperatorsGroupBox.TabIndex = 3;
            this.availableOperatorsGroupBox.TabStop = false;
            this.availableOperatorsGroupBox.Text = "Available Operators";
            // 
            // availableOperatorsListBox
            // 
            this.availableOperatorsListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.availableOperatorsListBox.FormattingEnabled = true;
            this.availableOperatorsListBox.Location = new System.Drawing.Point(3, 16);
            this.availableOperatorsListBox.Name = "availableOperatorsListBox";
            this.availableOperatorsListBox.Size = new System.Drawing.Size(369, 181);
            this.availableOperatorsListBox.TabIndex = 0;
            this.availableOperatorsListBox.DoubleClick += new System.EventHandler(this.AvailableOperatorsListBox_DoubleClick);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(697, 500);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(75, 23);
            this.backButton.TabIndex = 4;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // createWorkOrderButton
            // 
            this.createWorkOrderButton.Location = new System.Drawing.Point(604, 14);
            this.createWorkOrderButton.Name = "createWorkOrderButton";
            this.createWorkOrderButton.Size = new System.Drawing.Size(150, 35);
            this.createWorkOrderButton.TabIndex = 5;
            this.createWorkOrderButton.Text = "Create Work Order";
            this.createWorkOrderButton.UseVisualStyleBackColor = true;
            this.createWorkOrderButton.Visible = false;
            this.createWorkOrderButton.Click += new System.EventHandler(this.CreateWorkOrderButton_Click);
            // 
            // completeWorkOrderButton
            // 
            this.completeWorkOrderButton.Location = new System.Drawing.Point(550, 500);
            this.completeWorkOrderButton.Name = "completeWorkOrderButton";
            this.completeWorkOrderButton.Size = new System.Drawing.Size(130, 23);
            this.completeWorkOrderButton.TabIndex = 6;
            this.completeWorkOrderButton.Text = "Complete Work Order";
            this.completeWorkOrderButton.UseVisualStyleBackColor = true;
            this.completeWorkOrderButton.Visible = false;
            this.completeWorkOrderButton.Click += new System.EventHandler(this.CompleteWorkOrderButton_Click);
            // 
            // AssignWorkOrderDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 535);
            this.Controls.Add(this.completeWorkOrderButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.availableOperatorsGroupBox);
            this.Controls.Add(this.assignedOperatorsGroupBox);
            this.Controls.Add(this.workOrderGroupBox);
            this.Controls.Add(this.incidentGroupBox);
            this.Name = "AssignWorkOrderDetailForm";
            this.Text = "Work Order Details";
            this.Load += new System.EventHandler(this.AssignWorkOrderDetailForm_Load);
            this.incidentGroupBox.ResumeLayout(false);
            this.incidentGroupBox.PerformLayout();
            this.workOrderGroupBox.ResumeLayout(false);
            this.workOrderGroupBox.PerformLayout();
            this.assignedOperatorsGroupBox.ResumeLayout(false);
            this.availableOperatorsGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox incidentGroupBox;
        private System.Windows.Forms.Label incidentIdLabel;
        private System.Windows.Forms.Label reportDateLabel;
        private System.Windows.Forms.Label departmentLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.Label priorityLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.GroupBox workOrderGroupBox;
        private System.Windows.Forms.Label workOrderIdLabel;
        private System.Windows.Forms.Label startDateLabel;
        private System.Windows.Forms.Label endDateLabel;
        private System.Windows.Forms.Label repairReportLabel;
        private System.Windows.Forms.TextBox repairReportTextBox;
        private System.Windows.Forms.GroupBox assignedOperatorsGroupBox;
        private System.Windows.Forms.ListBox assignedOperatorsListBox;
        private System.Windows.Forms.GroupBox availableOperatorsGroupBox;
        private System.Windows.Forms.ListBox availableOperatorsListBox;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button createWorkOrderButton;
        private System.Windows.Forms.Button completeWorkOrderButton;
    }
}
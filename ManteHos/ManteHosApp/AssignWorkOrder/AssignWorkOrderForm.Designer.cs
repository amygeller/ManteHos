namespace ManteHosApp
{
    partial class AssignWorkOrderForm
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
            this.incidentsDataGridView = new System.Windows.Forms.DataGridView();
            this.incidentIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reportDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departmentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priorityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.incidentsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // incidentsDataGridView
            // 
            this.incidentsDataGridView.AllowUserToAddRows = false;
            this.incidentsDataGridView.AllowUserToDeleteRows = false;
            this.incidentsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.incidentsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.incidentsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.incidentIdColumn,
            this.reportDateColumn,
            this.departmentColumn,
            this.descriptionColumn,
            this.priorityColumn,
            this.statusColumn});
            this.incidentsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.incidentsDataGridView.Location = new System.Drawing.Point(0, 0);
            this.incidentsDataGridView.Name = "incidentsDataGridView";
            this.incidentsDataGridView.ReadOnly = true;
            this.incidentsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.incidentsDataGridView.Size = new System.Drawing.Size(800, 450);
            this.incidentsDataGridView.TabIndex = 0;
            this.incidentsDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.incidentsDataGridView_CellDoubleClick);
            // 
            // incidentIdColumn
            // 
            this.incidentIdColumn.HeaderText = "ID";
            this.incidentIdColumn.Name = "incidentIdColumn";
            this.incidentIdColumn.ReadOnly = true;
            this.incidentIdColumn.Width = 50;
            // 
            // reportDateColumn
            // 
            this.reportDateColumn.HeaderText = "Report Date";
            this.reportDateColumn.Name = "reportDateColumn";
            this.reportDateColumn.ReadOnly = true;
            // 
            // departmentColumn
            // 
            this.departmentColumn.HeaderText = "Department";
            this.departmentColumn.Name = "departmentColumn";
            this.departmentColumn.ReadOnly = true;
            // 
            // descriptionColumn
            // 
            this.descriptionColumn.HeaderText = "Description";
            this.descriptionColumn.Name = "descriptionColumn";
            this.descriptionColumn.ReadOnly = true;
            // 
            // priorityColumn
            // 
            this.priorityColumn.HeaderText = "Priority";
            this.priorityColumn.Name = "priorityColumn";
            this.priorityColumn.ReadOnly = true;
            this.priorityColumn.Width = 80;
            // 
            // statusColumn
            // 
            this.statusColumn.HeaderText = "Status";
            this.statusColumn.Name = "statusColumn";
            this.statusColumn.ReadOnly = true;
            this.statusColumn.Width = 100;
            // 
            // AssignWorkOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.incidentsDataGridView);
            this.Name = "AssignWorkOrderForm";
            this.Text = "Assign Work Order - Incidents";
            this.Load += new System.EventHandler(this.AssignWorkOrderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.incidentsDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView incidentsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn incidentIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn reportDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn departmentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priorityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;
    }
}
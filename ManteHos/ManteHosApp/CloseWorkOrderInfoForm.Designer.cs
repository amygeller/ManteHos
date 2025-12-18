namespace ManteHosApp
{
    partial class CloseWorkOrderInfoForm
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
            this.components = new System.ComponentModel.Container();
            this.UsedPartsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.UsedPartsDataGrid = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Needed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpUsedParts = new System.Windows.Forms.GroupBox();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblIncident = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblIncidentDescription = new System.Windows.Forms.Label();
            this.txtIncidentDescription = new System.Windows.Forms.TextBox();
            this.lblWOId = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.UsedPartsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsedPartsDataGrid)).BeginInit();
            this.grpUsedParts.SuspendLayout();
            this.SuspendLayout();
            // 
            // UsedPartsDataGrid
            // 
            this.UsedPartsDataGrid.AllowUserToAddRows = false;
            this.UsedPartsDataGrid.AllowUserToDeleteRows = false;
            this.UsedPartsDataGrid.AutoGenerateColumns = false;
            this.UsedPartsDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.UsedPartsDataGrid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.UsedPartsDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.UsedPartsDataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Quantity,
            this.Needed,
            this.Cost});
            this.UsedPartsDataGrid.DataSource = this.UsedPartsBindingSource;
            this.UsedPartsDataGrid.Location = new System.Drawing.Point(27, 19);
            this.UsedPartsDataGrid.Name = "UsedPartsDataGrid";
            this.UsedPartsDataGrid.Size = new System.Drawing.Size(637, 150);
            this.UsedPartsDataGrid.TabIndex = 0;
            this.UsedPartsDataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "ds_Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            // 
            // Quantity
            // 
            this.Quantity.DataPropertyName = "ds_Quantity";
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.Name = "Quantity";
            // 
            // Needed
            // 
            this.Needed.DataPropertyName = "ds_Needed";
            this.Needed.HeaderText = "Needed";
            this.Needed.Name = "Needed";
            // 
            // Cost
            // 
            this.Cost.DataPropertyName = "ds_Cost";
            this.Cost.HeaderText = "Cost";
            this.Cost.Name = "Cost";
            // 
            // grpUsedParts
            // 
            this.grpUsedParts.Controls.Add(this.lblTotalCost);
            this.grpUsedParts.Controls.Add(this.UsedPartsDataGrid);
            this.grpUsedParts.Location = new System.Drawing.Point(50, 204);
            this.grpUsedParts.Name = "grpUsedParts";
            this.grpUsedParts.Size = new System.Drawing.Size(687, 203);
            this.grpUsedParts.TabIndex = 1;
            this.grpUsedParts.TabStop = false;
            this.grpUsedParts.Text = "Used Parts";
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Location = new System.Drawing.Point(24, 181);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(58, 13);
            this.lblTotalCost.TabIndex = 1;
            this.lblTotalCost.Text = "Total Cost:";
            this.lblTotalCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lblTitle.Location = new System.Drawing.Point(46, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(184, 20);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Work Order Information";
            // 
            // lblIncident
            // 
            this.lblIncident.AutoSize = true;
            this.lblIncident.Location = new System.Drawing.Point(624, 29);
            this.lblIncident.Name = "lblIncident";
            this.lblIncident.Size = new System.Drawing.Size(60, 13);
            this.lblIncident.TabIndex = 3;
            this.lblIncident.Text = "Incident Id:";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(447, 27);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(58, 13);
            this.lblStartDate.TabIndex = 4;
            this.lblStartDate.Text = "Start Date:";
            // 
            // lblIncidentDescription
            // 
            this.lblIncidentDescription.AutoSize = true;
            this.lblIncidentDescription.Location = new System.Drawing.Point(624, 63);
            this.lblIncidentDescription.Name = "lblIncidentDescription";
            this.lblIncidentDescription.Size = new System.Drawing.Size(104, 13);
            this.lblIncidentDescription.TabIndex = 5;
            this.lblIncidentDescription.Text = "Incident Description:";
            // 
            // txtIncidentDescription
            // 
            this.txtIncidentDescription.Enabled = false;
            this.txtIncidentDescription.Location = new System.Drawing.Point(627, 79);
            this.txtIncidentDescription.Multiline = true;
            this.txtIncidentDescription.Name = "txtIncidentDescription";
            this.txtIncidentDescription.ReadOnly = true;
            this.txtIncidentDescription.Size = new System.Drawing.Size(152, 90);
            this.txtIncidentDescription.TabIndex = 6;
            // 
            // lblWOId
            // 
            this.lblWOId.AutoSize = true;
            this.lblWOId.Location = new System.Drawing.Point(260, 27);
            this.lblWOId.Name = "lblWOId";
            this.lblWOId.Size = new System.Drawing.Size(79, 13);
            this.lblWOId.TabIndex = 7;
            this.lblWOId.Text = "Work Order ID:";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(47, 63);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(117, 13);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Enter Description Here:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(50, 91);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(159, 78);
            this.txtDescription.TabIndex = 9;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(287, 63);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(83, 13);
            this.lblEndDate.TabIndex = 10;
            this.lblEndDate.Text = "Enter End Date:";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(290, 91);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 20);
            this.dtpEndDate.TabIndex = 11;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(654, 425);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close Work Order";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(22, 425);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(142, 35);
            this.btnBack.TabIndex = 13;
            this.btnBack.Text = "Back to All Work Orders";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // CloseWorkOrderInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(821, 485);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblWOId);
            this.Controls.Add(this.txtIncidentDescription);
            this.Controls.Add(this.lblIncidentDescription);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.lblIncident);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpUsedParts);
            this.Name = "CloseWorkOrderInfoForm";
            this.Text = "CloseWorkOrderInfoForm";
            this.Load += new System.EventHandler(this.CloseWorkOrderInfoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.UsedPartsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsedPartsDataGrid)).EndInit();
            this.grpUsedParts.ResumeLayout(false);
            this.grpUsedParts.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource UsedPartsBindingSource;
        private System.Windows.Forms.DataGridView UsedPartsDataGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Needed;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cost;
        private System.Windows.Forms.GroupBox grpUsedParts;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblIncident;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblIncidentDescription;
        private System.Windows.Forms.TextBox txtIncidentDescription;
        private System.Windows.Forms.Label lblWOId;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnBack;
    }
}
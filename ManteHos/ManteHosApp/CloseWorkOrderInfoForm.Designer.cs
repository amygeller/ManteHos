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
            this.UsedPartsDataGrid.Location = new System.Drawing.Point(25, 29);
            this.UsedPartsDataGrid.Name = "UsedPartsDataGrid";
            this.UsedPartsDataGrid.Size = new System.Drawing.Size(566, 150);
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
            this.grpUsedParts.Location = new System.Drawing.Point(34, 196);
            this.grpUsedParts.Name = "grpUsedParts";
            this.grpUsedParts.Size = new System.Drawing.Size(687, 223);
            this.grpUsedParts.TabIndex = 1;
            this.grpUsedParts.TabStop = false;
            this.grpUsedParts.Text = "Used Parts";
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Location = new System.Drawing.Point(24, 195);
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
            this.lblIncident.Location = new System.Drawing.Point(299, 27);
            this.lblIncident.Name = "lblIncident";
            this.lblIncident.Size = new System.Drawing.Size(57, 13);
            this.lblIncident.TabIndex = 3;
            this.lblIncident.Text = "Incident Id";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(636, 27);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(55, 13);
            this.lblStartDate.TabIndex = 4;
            this.lblStartDate.Text = "Start Date";
            // 
            // CloseWorkOrderInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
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
    }
}
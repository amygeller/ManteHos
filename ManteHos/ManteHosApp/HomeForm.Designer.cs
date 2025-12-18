namespace ManteHosApp
{
    partial class HomeForm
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
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.btnReportIncident = new System.Windows.Forms.Button();
            this.btnReviewIncident = new System.Windows.Forms.Button();
            this.btnCloseWorkOrder = new System.Windows.Forms.Button();
            this.btnAssignWorkOrder = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.welcomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLabel.Location = new System.Drawing.Point(0, 0);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Padding = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.welcomeLabel.Size = new System.Drawing.Size(84, 45);
            this.welcomeLabel.TabIndex = 0;
            this.welcomeLabel.Text = "label1";
            // 
            // btnReportIncident
            // 
            this.btnReportIncident.Location = new System.Drawing.Point(192, 121);
            this.btnReportIncident.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReportIncident.Name = "btnReportIncident";
            this.btnReportIncident.Size = new System.Drawing.Size(156, 80);
            this.btnReportIncident.TabIndex = 1;
            this.btnReportIncident.Text = "Report an Incident";
            this.btnReportIncident.UseVisualStyleBackColor = true;
            this.btnReportIncident.Click += new System.EventHandler(this.btnReportIncident_Click);
            // 
            // btnReviewIncident
            // 
            this.btnReviewIncident.Location = new System.Drawing.Point(192, 254);
            this.btnReviewIncident.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReviewIncident.Name = "btnReviewIncident";
            this.btnReviewIncident.Size = new System.Drawing.Size(156, 81);
            this.btnReviewIncident.TabIndex = 3;
            this.btnReviewIncident.Text = "Review Incidents";
            this.btnReviewIncident.UseVisualStyleBackColor = true;
            this.btnReviewIncident.Click += new System.EventHandler(this.btnReviewIncident_Click);
            // 
            // btnCloseWorkOrder
            // 
            this.btnCloseWorkOrder.Location = new System.Drawing.Point(448, 254);
            this.btnCloseWorkOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCloseWorkOrder.Name = "btnCloseWorkOrder";
            this.btnCloseWorkOrder.Size = new System.Drawing.Size(160, 81);
            this.btnCloseWorkOrder.TabIndex = 4;
            this.btnCloseWorkOrder.Text = "Close Work Order";
            this.btnCloseWorkOrder.UseVisualStyleBackColor = true;
            this.btnCloseWorkOrder.Click += new System.EventHandler(this.btnCloseWorkOrder_Click);
            // 
            // btnAssignWorkOrder
            // 
            this.btnAssignWorkOrder.Location = new System.Drawing.Point(448, 121);
            this.btnAssignWorkOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAssignWorkOrder.Name = "btnAssignWorkOrder";
            this.btnAssignWorkOrder.Size = new System.Drawing.Size(160, 80);
            this.btnAssignWorkOrder.TabIndex = 5;
            this.btnAssignWorkOrder.Text = "Assign Work Order";
            this.btnAssignWorkOrder.UseVisualStyleBackColor = true;
            this.btnAssignWorkOrder.Click += new System.EventHandler(this.btnAssignWorkOrder_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Location = new System.Drawing.Point(621, 374);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(123, 62);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.button1_Click);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackgroundImage = global::ManteHosApp.Properties.Resources.eea7d9bebe243e1ef116d2bc9ed51336;
            this.ClientSize = new System.Drawing.Size(827, 491);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnAssignWorkOrder);
            this.Controls.Add(this.btnCloseWorkOrder);
            this.Controls.Add(this.btnReviewIncident);
            this.Controls.Add(this.btnReportIncident);
            this.Controls.Add(this.welcomeLabel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "HomeForm";
            this.Text = "HomeForm";
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Button btnReportIncident;
        private System.Windows.Forms.Button btnReviewIncident;
        private System.Windows.Forms.Button btnCloseWorkOrder;
        private System.Windows.Forms.Button btnAssignWorkOrder;
        private System.Windows.Forms.Button btnLogout;
    }
}
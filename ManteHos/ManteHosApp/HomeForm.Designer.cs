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
            this.btnCreateWorkOrder = new System.Windows.Forms.Button();
            this.btnReviewIncident = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLabel.Location = new System.Drawing.Point(58, 46);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(64, 25);
            this.welcomeLabel.TabIndex = 0;
            this.welcomeLabel.Text = "label1";
            // 
            // btnReportIncident
            // 
            this.btnReportIncident.Location = new System.Drawing.Point(63, 161);
            this.btnReportIncident.Name = "btnReportIncident";
            this.btnReportIncident.Size = new System.Drawing.Size(130, 50);
            this.btnReportIncident.TabIndex = 1;
            this.btnReportIncident.Text = "report an incident";
            this.btnReportIncident.UseVisualStyleBackColor = true;
            // 
            // btnCreateWorkOrder
            // 
            this.btnCreateWorkOrder.Location = new System.Drawing.Point(63, 271);
            this.btnCreateWorkOrder.Name = "btnCreateWorkOrder";
            this.btnCreateWorkOrder.Size = new System.Drawing.Size(118, 55);
            this.btnCreateWorkOrder.TabIndex = 2;
            this.btnCreateWorkOrder.Text = "create work order";
            this.btnCreateWorkOrder.UseVisualStyleBackColor = true;
            // 
            // btnReviewIncident
            // 
            this.btnReviewIncident.Location = new System.Drawing.Point(330, 161);
            this.btnReviewIncident.Name = "btnReviewIncident";
            this.btnReviewIncident.Size = new System.Drawing.Size(113, 50);
            this.btnReviewIncident.TabIndex = 3;
            this.btnReviewIncident.Text = "review incidents";
            this.btnReviewIncident.UseVisualStyleBackColor = true;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReviewIncident);
            this.Controls.Add(this.btnCreateWorkOrder);
            this.Controls.Add(this.btnReportIncident);
            this.Controls.Add(this.welcomeLabel);
            this.Name = "HomeForm";
            this.Text = "HomeForm";
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Button btnReportIncident;
        private System.Windows.Forms.Button btnCreateWorkOrder;
        private System.Windows.Forms.Button btnReviewIncident;
    }
}
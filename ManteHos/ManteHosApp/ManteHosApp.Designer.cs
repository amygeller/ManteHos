namespace ManteHosApp
{
    partial class ManteHosApp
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
            this.reportIncidentButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // reportIncidentButton
            // 
            this.reportIncidentButton.Location = new System.Drawing.Point(309, 115);
            this.reportIncidentButton.Name = "reportIncidentButton";
            this.reportIncidentButton.Size = new System.Drawing.Size(159, 23);
            this.reportIncidentButton.TabIndex = 0;
            this.reportIncidentButton.Text = "Report Incident";
            this.reportIncidentButton.UseVisualStyleBackColor = true;
            this.reportIncidentButton.Click += new System.EventHandler(this.reportIncidentButton_Click);
            // 
            // ManteHosApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.reportIncidentButton);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ManteHosApp";
            this.Text = "ManteHosApp";
            this.Load += new System.EventHandler(this.ManteHosApp_Load);
            this.Click += new System.EventHandler(this.ManteHosApp_Click);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button reportIncidentButton;
    }
}


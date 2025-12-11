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
            this.initializeDbButton = new System.Windows.Forms.Button();
            this.loginButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // initializeDbButton
            // 
            this.initializeDbButton.Location = new System.Drawing.Point(300, 150);
            this.initializeDbButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.initializeDbButton.Name = "initializeDbButton";
            this.initializeDbButton.Size = new System.Drawing.Size(200, 50);
            this.initializeDbButton.TabIndex = 0;
            this.initializeDbButton.Text = "Initialize DB";
            this.initializeDbButton.UseVisualStyleBackColor = true;
            this.initializeDbButton.Click += new System.EventHandler(this.initializeDbButton_Click);
            // 
            // loginButton
            // 
            this.loginButton.Location = new System.Drawing.Point(300, 220);
            this.loginButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(200, 50);
            this.loginButton.TabIndex = 1;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = true;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // ManteHosApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.initializeDbButton);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ManteHosApp";
            this.Text = "ManteHosApp";
            this.Load += new System.EventHandler(this.ManteHosApp_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button initializeDbButton;
        private System.Windows.Forms.Button loginButton;
    }
}


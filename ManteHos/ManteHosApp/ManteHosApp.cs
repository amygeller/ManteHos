using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManteHosApp
{
    public partial class ManteHosApp : ManteHosFormBase
    {
        private bool dbInitialized = false;

        public ManteHosApp(IManteHosService service) : base(service)
        {
            InitializeComponent();
            this.service = service;
        }

        public ManteHosApp() : base()
        {
            InitializeComponent();
        }

        private void ManteHosApp_Load(object sender, EventArgs e)
        {

        }

        private void initializeDbButton_Click(object sender, EventArgs e)
        {
            service.DBInitialization();
            dbInitialized = true;
            MessageBox.Show("Database initialized successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            if (!dbInitialized)
            {
                MessageBox.Show("Please initialize the database first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoginForm loginForm = new LoginForm(service, this);
            loginForm.Show();
        }

        private void btnExitApp_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

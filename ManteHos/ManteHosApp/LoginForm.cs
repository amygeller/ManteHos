using ManteHos.Services;
using System;
using System.Windows.Forms;

namespace ManteHosApp
{
    public partial class LoginForm : ManteHosFormBase
    {
        ManteHosApp manteHosApp;
        public LoginForm(IManteHosService service, ManteHosApp manteHosApp) : base(service)
        {
            InitializeComponent();
            this.service = service;

            this.manteHosApp = manteHosApp;
        }

        public LoginForm() : base()
        {
            InitializeComponent();
        }

        private void login_button_Click(object sender, EventArgs e)
        {
            string loginName = username_input.Text.Trim();
            string password = password_input.Text;

            if (string.IsNullOrEmpty(loginName) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                service.Login(loginName, password);

                // Login successful - open HomeForm
                HomeForm home = new HomeForm(service, manteHosApp);
                home.Show();
                this.Close();
                manteHosApp.Hide();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}

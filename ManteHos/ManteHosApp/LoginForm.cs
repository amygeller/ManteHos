using ManteHos.Services;
using System;
using System.Windows.Forms;

namespace ManteHosApp
{
    public partial class LoginForm : ManteHosFormBase
    {
        public LoginForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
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
                HomeForm home = new HomeForm(service);
                home.Show();
                this.Close();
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

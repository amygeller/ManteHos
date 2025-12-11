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
    public partial class LoginForm : ManteHosFormBase
    {
        public LoginForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            this.service = service;
        }
        public LoginForm() :base()
        {
            InitializeComponent();
        }

        private void login_button_Click(object sender, EventArgs e)
        {
            string loginName = username_input.Text;
            string password = password_input.Text;

            try
            {
                service.Login(loginName, password);

                // Login erfolgreich → HomeForm öffnen
                HomeForm home = new HomeForm(service);
                home.Show();
                this.Hide();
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

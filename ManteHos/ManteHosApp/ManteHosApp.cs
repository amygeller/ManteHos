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
    public partial class ManteHosApp : Form
    {
        private IManteHosService service;
        public ManteHosApp(IManteHosService service)
        {
            InitializeComponent();
            this.service = service;
        }

        private void ManteHosApp_Load(object sender, EventArgs e)
        {

        }

        private void ManteHosApp_Click(object sender, EventArgs e)
        {

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
        }
    }
}

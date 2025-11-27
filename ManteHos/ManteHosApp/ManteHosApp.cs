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
        
        public ManteHosApp(IManteHosService service):base(service)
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

        private void ManteHosApp_Click(object sender, EventArgs e)
        {

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
        }
    }
}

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
    public partial class HomeForm : ManteHosFormBase
    {
        public HomeForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            this.service = service;

            welcomeLabel.Text = $"Welcome, {service.GetLoggedName()}";
        }

        public HomeForm()
        {
            InitializeComponent();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }
    }
}

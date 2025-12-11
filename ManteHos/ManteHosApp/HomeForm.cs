using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees;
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
            ApplyRolePemission();
        }

        public HomeForm()
        {
            InitializeComponent();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }

        private void ApplyRolePemission()
        {
            string role = service.GetLoggedRole();

            switch (role)
            {
                case "Master":
                    break;

                case "Employee":
                    btnCreateWorkOrder.Visible = false;
                    btnCreateWorkOrder.Enabled = false;
                    btnReviewIncident.Visible = false;
                    btnReviewIncident.Enabled = false;
                    break;

                case "Operator":
                    btnCreateWorkOrder.Enabled = false;
                    btnCreateWorkOrder.Visible = false;
                    break;
            }
        }
    }
}

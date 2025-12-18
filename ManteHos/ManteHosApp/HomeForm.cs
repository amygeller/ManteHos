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
        CloseWorkOrderForm closeWOForm;
        AssignWorkOrderForm assignWOForm;
        ReportIncidentForm reportIncidentForm;
        ReviewIncidentForm reviewIncidentForm;
        ManteHosApp manteHosApp;
        public HomeForm(IManteHosService service, ManteHosApp manteHosApp) : base(service)
        {
            InitializeComponent();
            this.service = service;

            this.manteHosApp = manteHosApp;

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
                    btnCloseWorkOrder.Enabled = false;
                    btnReviewIncident.Enabled = false;
                    break;

                case "Employee":
                    btnReviewIncident.Enabled = false;
                    btnCloseWorkOrder.Enabled = false;
                    btnAssignWorkOrder.Enabled = false;
                    break;

                case "Operator":
                    btnReviewIncident.Enabled = false;
                    btnAssignWorkOrder.Enabled = false;
                    break;

                case "Head":
                    btnCloseWorkOrder.Enabled=false;
                    btnAssignWorkOrder.Enabled = false;
                    break;
            }
        }

        private void btnCloseWorkOrder_Click(object sender, EventArgs e)
        {
            closeWOForm = new CloseWorkOrderForm(service);
            closeWOForm.Show();
            //this.Hide();
        }

        private void btnAssignWorkOrder_Click(object sender, EventArgs e)
        {
            assignWOForm = new AssignWorkOrderForm(service);
            assignWOForm.Show();
            //this.Hide();
        }

        private void button1_Click(object sender, EventArgs e) //Logout Button
        {
            service.Logout();
            this.Close();
            manteHosApp.Show();
        }

        private void btnReportIncident_Click(object sender, EventArgs e)
        {
            reportIncidentForm = new ReportIncidentForm(service);
            reportIncidentForm.Show();
        }

        private void btnReviewIncident_Click(object sender, EventArgs e)
        {
            reviewIncidentForm = new ReviewIncidentForm(service);
            reviewIncidentForm.Show();
        }
    }
}

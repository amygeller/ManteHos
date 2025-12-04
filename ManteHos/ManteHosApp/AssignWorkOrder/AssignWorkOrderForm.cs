using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ManteHos.Services;
using ManteHos.Entities;

namespace ManteHosApp
{
    public partial class AssignWorkOrderForm : ManteHosFormBase
    {
        public AssignWorkOrderForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            this.service = service;
        }

        public AssignWorkOrderForm() : base()
        {
            InitializeComponent();
        }

        private void AssignWorkOrderForm_Load(object sender, EventArgs e)
        {
            LoadIncidents();
        }

        private void LoadIncidents()
        {
            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var incidents = service.AssignWorkOrder_Step2_GetIncidents();

                // Clear existing rows
                incidentsDataGridView.Rows.Clear();

                // Populate the DataGridView
                foreach (var incident in incidents)
                {
                    incidentsDataGridView.Rows.Add(
                        incident.Id,
                        incident.ReportDate.ToString("yyyy-MM-dd HH:mm"),
                        incident.Department ?? "",
                        incident.Description ?? "",
                        incident.Priority.ToString(),
                        incident.Status.ToString()
                    );
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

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

        private void incidentsDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on the header row
            if (e.RowIndex < 0) return;

            try
            {
                // Get the incident ID from the first column of the selected row
                var incidentIdValue = incidentsDataGridView.Rows[e.RowIndex].Cells[0].Value;
                if (incidentIdValue == null)
                {
                    MessageBox.Show("Could not retrieve incident ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int incidentId = Convert.ToInt32(incidentIdValue);

                // Open the detail form
                var detailForm = new AssignWorkOrderDetailForm(service, incidentId);
                detailForm.ShowDialog();

                // Refresh the incidents list after the detail form is closed
                LoadIncidents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening incident details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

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
    public partial class AssignWorkOrderDetailForm : ManteHosFormBase
    {
        private int incidentId;
        private List<Operator> assignedOperators;
        private List<Operator> availableOperators;

        public AssignWorkOrderDetailForm(IManteHosService service, int incidentId) : base(service)
        {
            InitializeComponent();
            this.service = service;
            this.incidentId = incidentId;
            this.assignedOperators = new List<Operator>();
            this.availableOperators = new List<Operator>();
        }

        public AssignWorkOrderDetailForm() : base()
        {
            InitializeComponent();
            this.assignedOperators = new List<Operator>();
            this.availableOperators = new List<Operator>();
        }

        private void AssignWorkOrderDetailForm_Load(object sender, EventArgs e)
        {
            LoadIncidentInfo();
        }

        private void LoadIncidentInfo()
        {
            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var info = service.AssignWorkOrder_Step4_GetInfo(incidentId);
                var incident = info.Incident;
                var workOrder = info.WorkOrder;

                // Display Incident Information
                incidentIdLabel.Text = $"ID: {incident.Id}";
                reportDateLabel.Text = $"Report Date: {incident.ReportDate:yyyy-MM-dd HH:mm}";
                departmentLabel.Text = $"Department: {incident.Department ?? "N/A"}";
                descriptionTextBox.Text = incident.Description ?? "";
                priorityLabel.Text = $"Priority: {incident.Priority}";
                statusLabel.Text = $"Status: {incident.Status}";

                // Display Work Order Information
                if (workOrder != null)
                {
                    workOrderIdLabel.Text = $"Work Order ID: {workOrder.Id}";
                    startDateLabel.Text = $"Start Date: {workOrder.StartDate:yyyy-MM-dd HH:mm}";
                    endDateLabel.Text = workOrder.EndDate.HasValue
                        ? $"End Date: {workOrder.EndDate.Value:yyyy-MM-dd HH:mm}"
                        : "End Date: Not completed";
                    repairReportTextBox.Text = workOrder.RepairReport ?? "";
                    workOrderGroupBox.Visible = true;
                    createWorkOrderButton.Visible = false;
                    // Show Complete button only if work order is not completed
                    completeWorkOrderButton.Visible = !workOrder.EndDate.HasValue;
                }
                else
                {
                    workOrderGroupBox.Visible = false;
                    createWorkOrderButton.Visible = true;
                    completeWorkOrderButton.Visible = false;
                }

                // Display Assigned Operators
                assignedOperatorsListBox.Items.Clear();
                assignedOperators.Clear();
                foreach (var op in info.AssignedOperators)
                {
                    assignedOperators.Add(op);
                    assignedOperatorsListBox.Items.Add($"{op.FullName} (ID: {op.Id}) - Shift: {op.Shift}");
                }

                // Display Available Operators
                availableOperatorsListBox.Items.Clear();
                availableOperators.Clear();
                foreach (var op in info.AvailableOperators)
                {
                    availableOperators.Add(op);
                    availableOperatorsListBox.Items.Add($"{op.FullName} (ID: {op.Id}) - Shift: {op.Shift}");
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

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CreateWorkOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                service.AssignWorkOrder_Step4_CreateWorkOrder(incidentId);

                MessageBox.Show("Work order created successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh the form to show the newly created work order
                LoadIncidentInfo();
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

        private void AssignedOperatorsListBox_DoubleClick(object sender, EventArgs e)
        {
            if (assignedOperatorsListBox.SelectedIndex < 0) return;

            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get the selected operator
                var selectedOperator = assignedOperators[assignedOperatorsListBox.SelectedIndex];
                string operatorName = selectedOperator.FullName;

                // Show confirmation dialog
                DialogResult result = MessageBox.Show(
                    $"Do you want to remove operator '{operatorName}' from this work order?",
                    "Remove Operator",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    service.AssignWorkOrder_Step5_RemoveOperator(incidentId, selectedOperator.Id);

                    MessageBox.Show("Operator removed successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh the form to show updated operator lists
                    LoadIncidentInfo();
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

        private void AvailableOperatorsListBox_DoubleClick(object sender, EventArgs e)
        {
            if (availableOperatorsListBox.SelectedIndex < 0) return;

            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get the selected operator
                var selectedOperator = availableOperators[availableOperatorsListBox.SelectedIndex];
                string operatorName = selectedOperator.FullName;

                // Show confirmation dialog
                DialogResult result = MessageBox.Show(
                    $"Do you want to add operator '{operatorName}' to this work order?",
                    "Add Operator",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    service.AssignWorkOrder_Step6_AssignOperator(incidentId, selectedOperator.Id);

                    MessageBox.Show("Operator added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh the form to show updated operator lists
                    LoadIncidentInfo();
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

        private void CompleteWorkOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Show confirmation dialog
                DialogResult result = MessageBox.Show(
                    "Do you want to complete this work order?",
                    "Complete Work Order",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    service.AssignWorkOrder_Step7_CompleteWorkOrder(incidentId);

                    MessageBox.Show("Work order completed successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh the form to show updated information
                    LoadIncidentInfo();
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
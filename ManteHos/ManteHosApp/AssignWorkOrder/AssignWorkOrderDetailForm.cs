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

        // Track pending changes (not yet saved to database)
        private List<Operator> pendingAdditions;
        private List<Operator> pendingRemovals;
        private bool pendingCreateWorkOrder;

        public AssignWorkOrderDetailForm(IManteHosService service, int incidentId) : base(service)
        {
            InitializeComponent();
            this.service = service;
            this.incidentId = incidentId;
            this.assignedOperators = new List<Operator>();
            this.availableOperators = new List<Operator>();
            this.pendingAdditions = new List<Operator>();
            this.pendingRemovals = new List<Operator>();
            this.pendingCreateWorkOrder = false;
        }

        public AssignWorkOrderDetailForm() : base()
        {
            InitializeComponent();
            this.assignedOperators = new List<Operator>();
            this.availableOperators = new List<Operator>();
            this.pendingAdditions = new List<Operator>();
            this.pendingRemovals = new List<Operator>();
            this.pendingCreateWorkOrder = false;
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
                }
                else
                {
                    workOrderGroupBox.Visible = false;
                    createWorkOrderButton.Visible = true;
                }

                // Reset pending changes when loading fresh data
                pendingAdditions.Clear();
                pendingRemovals.Clear();
                pendingCreateWorkOrder = false;

                // Load Assigned Operators
                assignedOperators.Clear();
                foreach (var op in info.AssignedOperators)
                {
                    assignedOperators.Add(op);
                }

                // Load Available Operators
                availableOperators.Clear();
                foreach (var op in info.AvailableOperators)
                {
                    availableOperators.Add(op);
                }

                // Refresh the UI
                RefreshOperatorListBoxes();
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

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (service == null)
                {
                    MessageBox.Show("Service is not available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create work order if pending
                if (pendingCreateWorkOrder)
                {
                    service.AssignWorkOrder_Step4_CreateWorkOrder(incidentId);
                    pendingCreateWorkOrder = false;
                }

                // Process all pending removals
                foreach (var op in pendingRemovals)
                {
                    service.AssignWorkOrder_Step5_RemoveOperator(incidentId, op.Id);
                }

                // Process all pending additions
                foreach (var op in pendingAdditions)
                {
                    service.AssignWorkOrder_Step6_AssignOperator(incidentId, op.Id);
                }

                // Clear pending lists
                pendingAdditions.Clear();
                pendingRemovals.Clear();

                MessageBox.Show("Changes saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Close the form after saving
                this.Close();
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

        private void CreateWorkOrderButton_Click(object sender, EventArgs e)
        {
            // Mark work order creation as pending (will be saved when Save is clicked)
            pendingCreateWorkOrder = true;

            // Update UI to show work order section (with placeholder info)
            workOrderIdLabel.Text = "Work Order ID: (Pending save)";
            startDateLabel.Text = $"Start Date: {DateTime.Now:yyyy-MM-dd HH:mm}";
            endDateLabel.Text = "End Date: Not completed";
            repairReportTextBox.Text = "";
            workOrderGroupBox.Visible = true;
            createWorkOrderButton.Visible = false;
        }

        private void AssignedOperatorsListBox_DoubleClick(object sender, EventArgs e)
        {
            if (assignedOperatorsListBox.SelectedIndex < 0) return;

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
                // If this operator was pending addition, just remove from pending additions
                if (pendingAdditions.Contains(selectedOperator))
                {
                    pendingAdditions.Remove(selectedOperator);
                }
                else
                {
                    // Otherwise, add to pending removals
                    pendingRemovals.Add(selectedOperator);
                }

                // Update UI: move operator from assigned to available
                assignedOperators.Remove(selectedOperator);
                availableOperators.Add(selectedOperator);

                RefreshOperatorListBoxes();
            }
        }

        private void AvailableOperatorsListBox_DoubleClick(object sender, EventArgs e)
        {
            if (availableOperatorsListBox.SelectedIndex < 0) return;

            // Get the selected operator
            var selectedOperator = availableOperators[availableOperatorsListBox.SelectedIndex];
            string operatorName = selectedOperator.FullName;

            // Check shift compatibility with currently assigned operators
            if (assignedOperators.Any())
            {
                var requiredShift = assignedOperators.First().Shift;
                if (selectedOperator.Shift != requiredShift)
                {
                    MessageBox.Show($"Operator must be in the {requiredShift} shift to be assigned to this work order.",
                        "Shift Mismatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            // Show confirmation dialog
            DialogResult result = MessageBox.Show(
                $"Do you want to add operator '{operatorName}' to this work order?",
                "Add Operator",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // If this operator was pending removal, just remove from pending removals
                if (pendingRemovals.Contains(selectedOperator))
                {
                    pendingRemovals.Remove(selectedOperator);
                }
                else
                {
                    // Otherwise, add to pending additions
                    pendingAdditions.Add(selectedOperator);
                }

                // Update UI: move operator from available to assigned
                availableOperators.Remove(selectedOperator);
                assignedOperators.Add(selectedOperator);

                RefreshOperatorListBoxes();
            }
        }

        private void RefreshOperatorListBoxes()
        {
            // Refresh assigned operators list
            assignedOperatorsListBox.Items.Clear();
            foreach (var op in assignedOperators)
            {
                assignedOperatorsListBox.Items.Add($"{op.FullName} (ID: {op.Id}) - Shift: {op.Shift}");
            }

            // Refresh available operators list (show all operators regardless of shift)
            availableOperatorsListBox.Items.Clear();
            foreach (var op in availableOperators)
            {
                availableOperatorsListBox.Items.Add($"{op.FullName} (ID: {op.Id}) - Shift: {op.Shift}");
            }
        }
    }
}
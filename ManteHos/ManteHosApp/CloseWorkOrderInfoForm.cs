using ManteHos.Entities;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace ManteHosApp
{
    public partial class CloseWorkOrderInfoForm : ManteHosFormBase
    {
        private WorkOrder workOrder;
        public CloseWorkOrderInfoForm()
        {
            InitializeComponent();
        }

        public CloseWorkOrderInfoForm(IManteHosService service, WorkOrder workOrder) : base(service)
        {
            InitializeComponent();
            this.workOrder = workOrder;

            //loading all of the workOrder attributes

            //if (workOrder.UsedParts != null)
            //{
               // grpUsedParts.Visible = true;
               // float totalCost = workOrder.UsedParts.Sum(up => up.Part.UnitPrice * up.Quantity);
                //lblTotalCost.Text = $"Total Cost: {totalCost}";
           // }

        }

        private void CloseWorkOrderInfoForm_Load(object sender, EventArgs e)
        {
            lblWOId.Text = $"Work Order ID: {this.workOrder.Id}";
            lblStartDate.Text = $"StartDate: {this.workOrder.StartDate.ToShortDateString()}";
            lblIncident.Text = $"Incident ID: {this.workOrder.Incident.Id}";
            txtIncidentDescription.Text = this.workOrder.Incident.Description;
            dtpEndDate.Value= DateTime.Now;


            ICollection<UsedPart> part = this.workOrder.UsedParts;
            UsedPartsGroupLoad(part);
        }

        private void UsedPartsGroupLoad(ICollection<UsedPart> part)
        {
            if (part != null)
            {
                BindingList<UsedPartDisplay> bindingList = new BindingList<UsedPartDisplay>();
                foreach (UsedPart p in part)
                    bindingList.Add(new UsedPartDisplay
                    {
                        Id = p.Id,
                        Quantity = p.Quantity,
                        Needed = p.Needed,
                        UnitCost = p.Part.UnitPrice
                    });
                UsedPartsBindingSource.DataSource = bindingList;


                float totalCost = workOrder.UsedParts.Sum(up => up.Part.UnitPrice * up.Quantity);
                lblTotalCost.Text = $"Total Cost: {totalCost}";

                grpUsedParts.Visible = true;
            }
            else
            {
                grpUsedParts.Visible = false;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            string description = txtDescription.Text;
            DateTime end = dtpEndDate.Value;
            try
            {
                this.workOrder.Close(end, description);
                service.Commit();
                MessageBox.Show("Work Order Closed Sucessfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ServiceException ex)
            {
                    MessageBox.Show(ex.Message, "Close Work Order Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
    //I am creating this class to use instead of the anonymous binding list, so that I can have info from usedpart and part
    class UsedPartDisplay
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public bool Needed { get; set; }
        public float UnitCost { get; set; }
        public float LineTotal => UnitCost * Quantity;
    }
}

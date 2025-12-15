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

            if (workOrder.UsedParts != null)
            {
                grpUsedParts.Visible = true;
                float totalCost = workOrder.UsedParts.Sum(up => up.Part.UnitPrice * up.Quantity);
                lblTotalCost.Text = $"Total Cost: {totalCost}";
            }

        }

        private void CloseWorkOrderInfoForm_Load(object sender, EventArgs e)
        {
            ICollection<UsedPart> part = workOrder.UsedParts;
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
            } else
            {
                grpUsedParts.Visible = false;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

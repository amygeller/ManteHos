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

            

        }

        private void CloseWorkOrderInfoForm_Load(object sender, EventArgs e)
        {
            ICollection<UsedPart> part = workOrder.UsedParts;
            if (part != null)
            {
                BindingList<Object> bindingList = new BindingList<Object>();
                foreach (UsedPart p in part)
                    bindingList.Add(new
                    {
                        ds_Id = p.Id,
                        ds_Quantity = p.Quantity,
                        ds_Needed = p.Needed
                    });
                UsedPartsBindingSource.DataSource = bindingList;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}

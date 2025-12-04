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
    public partial class CloseWorkOrderForm : ManteHosFormBase
    {
        public CloseWorkOrderForm()
        {
            InitializeComponent();
        }
        
        public CloseWorkOrderForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            //this.service = service;
            LoadData();
        }

        public void LoadData()
        {
            ICollection<WorkOrder> workO = service.GetOperatorOpenWorkOrders();
            BindingList<Object> bindingList = new BindingList<Object>();
            foreach (WorkOrder w in workO)
                bindingList.Add(new
                {  
                    ds_Id = w.Id,
                    ds_StartDate = w.StartDate,
                    ds_Incident = w.Incident
                });
            CloseWOBindingSource.DataSource = bindingList;
        }

        private void CloseWorkOrderForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

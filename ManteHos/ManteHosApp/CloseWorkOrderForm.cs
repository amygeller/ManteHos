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
           // LoadData();
        }

        //public void LoadData()
        //{
            //ICollection<WorkOrder> workO = service.GetOperatorOpenWorkOrders();
            //BindingList<Object> bindingList = new BindingList<Object>();
            //foreach (WorkOrder w in workO)
               // bindingList.Add(new
                //{  
                   // ds_Id = w.Id,
                   // ds_StartDate = w.StartDate,
                    //ds_Incident = w.Incident
                //});
           // CloseWOBindingSource.DataSource = bindingList;
       // }

        private void CloseWorkOrderForm_Load(object sender, EventArgs e)
        {
            ICollection<WorkOrder> workO = service.GetOperatorOpenWorkOrders();
            BindingList<Object> bindingList = new BindingList<Object>();
            foreach (WorkOrder w in workO)
                bindingList.Add(new
                {
                    ds_Id = w.Id,
                    ds_StartDate = w.StartDate,
                    ds_Incident = w.Incident.Description
                });
            CloseWOBindingSource.DataSource = bindingList;
            CloseButton.UseColumnTextForButtonValue = true; //not sure if i need this?

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0){ return;} //prevents clicking on header

            if (dataGridView1.Columns[e.ColumnIndex].Name == "CloseButton")
            {
                var row = dataGridView1.Rows[e.RowIndex].DataBoundItem;
                if(row == null) { return; }

                int woID = (int)row.GetType().GetProperty("ds_Id").GetValue(row);

                WorkOrder fullWO = service.GetWorkOrder(woID);
                //then open CloseWorkOrderInfoForm
                var detailsForm = new CloseWorkOrderInfoForm(service, fullWO);
                if (detailsForm.ShowDialog() == DialogResult.OK)
                {
                    this.Close();
                }
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

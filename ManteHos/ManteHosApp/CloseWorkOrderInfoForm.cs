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
    }
}

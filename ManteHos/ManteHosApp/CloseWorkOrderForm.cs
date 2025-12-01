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
            this.service = service;
        }

        private void CloseWorkOrderForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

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
    public partial class ReportIncidentForm : ManteHosFormBase
    {
        public ReportIncidentForm(IManteHosService service) : base (service)
        {
            InitializeComponent();
            this.service = service;
        }

        public ReportIncidentForm() : base()
        {
            InitializeComponent();
        }

        private void ReportIncidentForm_Load(object sender, EventArgs e)
        {

        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void BackButton_Click(object sender, EventArgs e)
        {

        }
    }
}

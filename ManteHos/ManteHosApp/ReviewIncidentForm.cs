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
    public partial class ReviewIncidentForm : ManteHosFormBase
    {   
        public ReviewIncidentForm(IManteHosService service) : base (service)
        {
            InitializeComponent();
            this.service = service;
        }
        public ReviewIncidentForm() : base()
        {
            InitializeComponent();
        }

        private void ReviewIncidentForm_Load(object sender, EventArgs e)
        {

        }
    }
}

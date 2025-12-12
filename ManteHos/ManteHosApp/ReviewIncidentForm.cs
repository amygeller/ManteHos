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
        //private Form previousForm dont forget to implement previousForm when connecting all forms together
        private List<Incident> incidents;
        private Incident selectedIncident;
        public ReviewIncidentForm(IManteHosService service) : base (service) 
        {
            InitializeComponent();
            this.service = service;
        }
        public ReviewIncidentForm() : base()
        {
            InitializeComponent();
        }

      

        private void priorityComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ReviewIncidentForm_Load_1(object sender, EventArgs e)
        {
            LoadPendingIncidents();
        }

        private void LoadPendingIncidents()
        {
            try
            {
                incidents = service.GetIncidentsPendingReview().ToList();

            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}

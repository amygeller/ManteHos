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

        private void ReviewIncidentForm_Load(object sender, EventArgs e)
        {
            LoadPendingIncidents();
            //LoadAreas();
            //LoadPriorities();
        }

        //loading created incidents
        private void LoadPendingIncidents()
        {
            try
            {
                incidentsListBox.Items.Clear();
                IEnumerable<Incident> incidents = service.GetIncidentsPendingReview();

                foreach (Incident incident in incidents)
                {
                    incidentsListBox.Items.Add(incident);
                }

                incidentsListBox.DisplayMember = "Description";

            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void LoadAreas()
        {
            IEnumerable<Incident> incidents = service.GetIncidentsPendingReview();

            IEnumerable<string> areaNames = incidents.Where(i => i.Area != null).Select(i => i.Area.Name).Distinct();

            foreach(string name in areaNames)
            {
                areaComboBox.Items.Add(name);
            }
        }

        private void LoadPriorities()
        {
            priorityComboBox.Items.Clear();

            string[] priorities = Enum.GetNames(typeof(Priority));
            priorityComboBox.Items.AddRange(priorities);
        }

        private void incidentsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedIncident = (Incident)incidentsListBox.SelectedItem; 
            if(selectedIncident == null)
            {
                return;
            }

            descriptionTextBox.Text = selectedIncident.Description;
            departmentTextBox.Text = selectedIncident.Department;
            dateTextBox.Text = selectedIncident.ReportDate.ToString("yyyy-MM-dd");

            //reset UI
           // acceptButton.Checked = false;
           // rejectButton.Checked = false;

           // areaComboBox.Enabled = false;
           // priorityComboBox.Enabled = false;
          //  rejectionReasonTextBox.Enabled = false;
          
        }

        private void acceptButton_CheckedChanged(object sender, EventArgs e)
        {
            if(acceptButton.Checked)
            {
                areaComboBox.Enabled = true;
                priorityComboBox.Enabled = true;
                rejectionReasonTextBox.Enabled = false;
            }
        }
    }

}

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
    public partial class ReportIncidentForm : ManteHosFormBase
    {
        //private Form previousForm;
        public ReportIncidentForm(IManteHosService service) : base (service) //Form previousForm
        {
            InitializeComponent();
            this.service = service;
            //this.previousForm = previousForm;
        }

        public ReportIncidentForm() : base()
        {
            InitializeComponent();
            //dateLabel.Text = DateTime.Now.ToString();
        }

        private void ReportIncidentForm_Load(object sender, EventArgs e)
        {
           dateTimePicker1.Value = DateTime.Now;
           dateTimePicker1.Enabled = false;
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
           // try
           // {
                string department = DepartmentBox.Text.Trim();
                string description = DescriptionBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(department))
                {
                    MessageBox.Show("Please enter a department.",
                        "Missing Information.");
                        //,
                       // MessageBoxButtons.OK,
                       // MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(description))
                {
                    MessageBox.Show("Please enter a desciption of the incident.",
                        "Missing Information");
                        //,
                       // MessageBoxButtons.OK,
                       // MessageBoxIcon.Warning);
                    return;
                }

            try
            { 
                Employee reporter = service.GetLoggedEmployee();

                service.ReportIncident(department, description, reporter);

                MessageBox.Show("Incident reported sucessfully!");
                this.Close(); //user finished reporting incident
            
                    //,
                  //  MessageBoxButtons.OK,
                   // MessageBoxIcon.Information);

               // DepartmentBox.Text = "";
               // DescriptionBox.Text = "";
            }
            catch(ServiceException ex)
            {
                MessageBox.Show(ex.Message);
                    //, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           // catch(Exception ex)
            //{
            //    MessageBox.Show("Unexpected Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            //if (previousForm != null)
            //{
           // //    previousForm.Show();
           // }
            this.Close(); //go back to previous form
        }

        private void DepartmentBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FORM_WITH_INHERITENCE
{
    public partial class Form1 : Form
    {
        Doctor dr;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbSpec.SelectedItem != null) { 
                 dr = new Doctor(txtid.Text, txtName.Text, cmbSpec.SelectedItem.ToString());
                string data = string.Format($"ID {dr.id}\tName {dr.name}\tSpec {dr.Spec}");
                MessageBox.Show(data);
                lblData.Text = data;

            }
            else
            {
                lblData.Text = "Select Specialization";
                lblData.ForeColor = Color.Red;
                //MessageBox.Show("Please Select item");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbSpec.Text=("-----------PLease Select The Items-----------");
            cmbSpec.Items.Add("Cardiologist");
            cmbSpec.Items.Add("Neurosurgon");
            cmbSpec.Items.Add("Getro");
            cmbSpec.Items.Add("ENT");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Patient p = new Patient(txtPname.Text);
            string data = string.Format($"Patient Name : {p.name}");
            MessageBox.Show($"The Patient {p.name} assign to doctor {dr.name}");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

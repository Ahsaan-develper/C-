using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DISCONNECTED_LAYER.DAL;
namespace DISCONNECTED_LAYER.PAL
{
    public partial class Add_Record : Form
    {
        public Add_Record()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
           
            int doct_id = int.Parse(txtDoctid.Text);
            string doc_Name = txtDoctName.Text;
            int hospital_id = int.Parse(txthodpitalid.Text);
            BAL.Doctors dr = new BAL.Doctors(doct_id, doc_Name, hospital_id);
            try
            {
                DatabaseQry.AddRecord(dr);
                MessageBox.Show("Record is added");
            }
            catch (SqlException err)
            {
                MessageBox.Show("Record Not add"+ err);
            }
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void lblDoctorName_Click(object sender, EventArgs e)
        {

        }

        private void lblHospitalid_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

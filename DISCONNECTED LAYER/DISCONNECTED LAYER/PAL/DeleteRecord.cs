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
using DISCONNECTED_LAYER.BAL;

namespace DISCONNECTED_LAYER.PAL
{
    public partial class DeleteRecord : Form
    {
        int doct_id;
        public DeleteRecord()
        {
            InitializeComponent();
        }

        private void btndeleterecord_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure for delete ?","Confirm Deleetion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //DAL.DatabaseQry.deleteRecord(doct_id);
            }
            else
            {
                MessageBox.Show("Cancel deletion");
            }
        }

        private void DeleteRecord_Load(object sender, EventArgs e)
        {
            SqlDataReader reader = DAL.DatabaseQry.getID();
            while (reader.Read())
            {
                cmbDoctid.Items.Add(reader["doct_id"].ToString());
            }
        }

        private void cmbDoctid_SelectedIndexChanged(object sender, EventArgs e)
        {
            doct_id=int.Parse(cmbDoctid.SelectedText.ToString());
            SqlDataReader myReader=DAL.DatabaseQry.getRecord(doct_id);
            while (myReader.Read())
            {
                txtDoctorName.Text = myReader["doc_Name"].ToString();
                txtHospID.Text = myReader["hospital_id"].ToString();
            }
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            doct_id = int.Parse(comboBox1.SelectedItem.ToString());
            SqlDataReader myReader = DAL.DatabaseQry.getRecord(doct_id);
            while (myReader.Read())
            {
                txtDoctName.Text = myReader["doc_Name"].ToString();
                txthodpitalid.Text = myReader["hospital_id"].ToString();
            }
        }

        private void DeleteRecord_Load_1(object sender, EventArgs e)
        {
            SqlDataReader reader = DAL.DatabaseQry.getID();
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["doct_id"].ToString());
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            
            if (MessageBox.Show("Are you sure for delete ?", "Confirm Deletion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DAL.DatabaseQry.deleteRecord(doct_id);
                MessageBox.Show("Data is deleted");
            }
            else
            {
                MessageBox.Show("Cancel deletion");
            }
            Home home = new Home();
            home.Show();
            this.Hide();
        }
    }
}

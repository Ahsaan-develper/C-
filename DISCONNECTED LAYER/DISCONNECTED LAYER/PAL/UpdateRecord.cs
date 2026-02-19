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

namespace DISCONNECTED_LAYER.PAL
{
    public partial class UpdateRecord : Form
    {
        public UpdateRecord()
        {
            InitializeComponent();
        }

        private void cmbupdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            int doct_id = int.Parse(cmbupdate.SelectedItem.ToString());
            SqlDataReader reader = DAL.DatabaseQry.getRecord(doct_id);
            while (reader.Read())
            {
                txtdoctname.Text = reader["doc_Name"].ToString();
                txthopid.Text = reader["hospital_id"].ToString();
            }
        }

        private void UpdateRecord_Load(object sender, EventArgs e)
        {
            SqlDataReader reader = DAL.DatabaseQry.getID();
            while (reader.Read())
            {
                cmbupdate.Items.Add(reader["doct_id"].ToString());
            }
        }

        private void btnupdateRecord_Click(object sender, EventArgs e)
        {
            int doct_id=int.Parse(cmbupdate.SelectedItem.ToString());
            if (MessageBox.Show("Do you want to update record", "Confirm Updation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string name = txtdoctname.Text;
                int h_id = int.Parse(txthopid.Text);
                DAL.DatabaseQry.updateRecord(doct_id,name,h_id);
                MessageBox.Show("Information is update");
            }
            else
            {
                MessageBox.Show("Update canecelled");
            }
            Home home = new Home();
            home.Show();
            this.Hide();
        }
        

    }
}

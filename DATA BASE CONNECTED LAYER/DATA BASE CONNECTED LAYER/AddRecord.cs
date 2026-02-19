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

namespace DATA_BASE_CONNECTED_LAYER
{
    public partial class AddRecord : Form
    {
        public AddRecord()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string PNO =txtPNO.Text;
            string PNAME=txtPNAME.Text;
            int BUDGET=int.Parse(txtBUDGET.Text);
            DataAccess.AddRecord(PNO, PNAME, BUDGET);
        }
    }
}

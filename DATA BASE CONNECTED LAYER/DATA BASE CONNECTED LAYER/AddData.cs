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
    public partial class AddData : Form
    {
        public AddData()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            int Customer_ID =int.Parse(txtid.Text);
            string customer_Name = txtName.Text;
            string customer_Address = txtAddress.Text;
            string customer_City = txtCity.Text;
            string customer_State = txtState.Text;
            string cusomer_Postal_Code = txtPostalCode.Text;
            DataFetch.AddData(Customer_ID,customer_Name,customer_Address,customer_City,customer_State,cusomer_Postal_Code);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string delete =
        }
    }
}

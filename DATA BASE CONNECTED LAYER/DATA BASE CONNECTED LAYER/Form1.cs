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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnDatabaseConnection_Click(object sender, EventArgs e)
        {
            
            SqlConnection connection = DataAccess.getConnection();
            if (connection.State== ConnectionState.Open)
            {
                btnDatabaseConnection.ForeColor = Color.Red;
                btnDatabaseConnection.BackColor = Color.FloralWhite;
                btnDatabaseConnection.Text = "Connected successfully";
            }
            else
            {
                btnDatabaseConnection.ForeColor = Color.Red;
                btnDatabaseConnection.BackColor = Color.FloralWhite;
                btnDatabaseConnection.Text = "Connection failed ";
            }
           
        }

        private void btnDataLoad_Click(object sender, EventArgs e)
        {
            SqlDataReader reader = DataAccess.getData();
            btnDataLoad.ForeColor = Color.Red;
            btnDataLoad.BackColor = Color.FloralWhite;
            //string result = "";
            while (reader.Read())
            {
                string PNO    = reader["PNO"].ToString();
                string PNAME  = reader["PNAME"].ToString();
                string BUDGET = reader["BUDGET"].ToString();
                string result =$" {PNO}  {PNAME} ";
                cmbDataLoad.Items.Add(result);
            }
            //cmbDataLoad.Items.Add(result);
        }

        private void btnAddData_Click(object sender, EventArgs e)
        {
            AddData add = new AddData();
            add.Show();
            this.Hide();
        }

        private void btndatabaseconnect_Click(object sender, EventArgs e)
        {
            SqlConnection connect = DataFetch.getconnection();
            if (connect.State == ConnectionState.Open)
            {
                btndatabaseconnect.ForeColor = Color.Red;
            }
            else
            {
                btndatabaseconnect.ForeColor = Color.Yellow;
            }
        }

        private void rich_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            SqlDataReader reader = DataFetch.fetchData();
            string result = "";
            while (reader.Read())
            {
                string Customer_ID = reader["Customer_ID"].ToString();
                string customer_Name = reader["customer_Name"].ToString();
                string customer_Address = reader["customer_Address"].ToString();
                string customer_City = reader["customer_City"].ToString();
                string customer_State = reader["customer_State"].ToString();
                string cusomer_Postal_Code = reader["cusomer_Postal_Code"].ToString();
                 result += string.Format($"{Customer_ID}\t\t{customer_Name}\t\t{customer_Address}\t\t{customer_City}\t\t{customer_State}\t\t{cusomer_Postal_Code}\n");
                
            }
            rich.Text = result;
        }
    }
}

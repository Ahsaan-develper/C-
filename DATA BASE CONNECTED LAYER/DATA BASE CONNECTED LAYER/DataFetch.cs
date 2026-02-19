using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DATA_BASE_CONNECTED_LAYER
{
    class DataFetch
    {
        public static SqlConnection getconnection()
        {
            string strconnect = @"Data Source = DESKTOP-NDSNT3U\SQLEXPRESS;Initial Catalog=OrderPlacement;Integrated Security=true;";
            SqlConnection connect = new SqlConnection(strconnect);
            try
            {
                connect.Open();
                MessageBox.Show("database is connected");
            }catch(SqlException err)
            {
                MessageBox.Show("Failed!!");
            }
            return connect;
        }
        public static SqlDataReader fetchData()
        {
            string qry = "select Customer_ID,customer_Name,customer_Address,customer_City,customer_State,cusomer_Postal_Code from T_Customer;";
            SqlConnection connect = getconnection();
            SqlCommand command = new SqlCommand(qry, connect);
            SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }
        public static void AddData(int Customer_ID,string customer_Name,string customer_Address,string customer_City,string customer_State,string cusomer_Postal_Code )
        {
            string qry = "INSERT INTO T_Customer (Customer_ID,customer_Name,customer_Address,customer_City,customer_State,cusomer_Postal_Code) VALUES (@Customer_ID,@customer_Name,@customer_Address,@customer_City,@customer_State,@cusomer_Postal_Code)";
            SqlConnection connect = getconnection();
            SqlCommand command = new SqlCommand(qry, connect);
            command.Parameters.AddWithValue("Customer_ID", Customer_ID);
            command.Parameters.AddWithValue("customer_Name", customer_Name);
            command.Parameters.AddWithValue("customer_Address", customer_Address);
            command.Parameters.AddWithValue("customer_City", customer_City);
            command.Parameters.AddWithValue("customer_State", customer_State);
            command.Parameters.AddWithValue("cusomer_Postal_Code", cusomer_Postal_Code);
            command.ExecuteNonQuery();
        }
        public static void Delete (int Customer_ID)
        {
            string YourConnection = "Your connection is here";
            string qry = "delete from T_Customer where Customer_ID=20;";
            SqlConnection connect = new SqlConnection(YourConnection);
            SqlCommand command = new SqlCommand(qry, connect);
            command.Parameters.Remove(Customer_ID);
            command.ExecuteNonQuery();
        }
    }
}

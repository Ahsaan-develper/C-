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
    class DataAccess
    {
        public static SqlConnection getConnection()
        {
            string strConnection = @"Data Source = DESKTOP-NDSNT3U\SQLEXPRESS; Initial Catalog=EMPLOYEE;Integrated Security= true;";
            SqlConnection connection = new SqlConnection(strConnection);
            try
            {
                connection.Open();
                MessageBox.Show("Database is connected");
            }
            catch (SqlException err)
            {
                MessageBox.Show("Database not connected!!!");
            }


            return connection;
        }
        public static SqlDataReader getData()
        {
            string qry = "select PNO,PNAME,BUDGET from T_PROJECT;";
            SqlConnection connection =  getConnection();
            SqlCommand command = new  SqlCommand(qry, connection);
            SqlDataReader reader = command.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }
        public static void AddRecord(string PNO , string PNAME,int BUDGET)
        {
            string qry = "INSERT INTO T_PROJECT (PNO , PNAME, BUDGET) VALUES (@PNO, @PNAME, @BUDGET)";
            SqlConnection connection = getConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.Parameters.AddWithValue("PNO",PNO);
            command.Parameters.AddWithValue("PNAME", PNAME);
            command.Parameters.AddWithValue("BUDGET", BUDGET);
            command.ExecuteNonQuery();
        }
    }
}

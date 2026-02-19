using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DISCONNECTED_LAYER.BAL;

namespace DISCONNECTED_LAYER.DAL
{
    class DatabaseQry
    {
        public static SqlConnection GetConnection()
        {
            string strConnnection = @"Data Source = DESKTOP-NDSNT3U\SQLEXPRESS; Initial Catalog = HospitalManagementSystem;Integrated Security=true;";
            SqlConnection connection = new SqlConnection(strConnnection);
            try
            {
                connection.Open();
            }
            catch (SqlException)
            {
                MessageBox.Show("Database not connected");
            }
            return connection;
        }
        public static SqlDataReader getData()
        {
            string qry = "select doct_id,doc_Name,hospital_id from doctors";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            return command.ExecuteReader();
        }
        public static DataSet getDataAdapter()
        {
            string qry = "select doct_id,doc_Name,hospital_id from doctors";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataSet ds = new DataSet();
            adapter.Fill(ds, "doctors");
            return ds;
        }
        public static void AddRecord(Doctors dr)
        {
            string qry = "INSERT INTO doctors ( doct_id, doc_Name, hospital_id) VALUES (@doct_id,@doc_Name,@hospital_id)";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("@doct_id", dr.Doct_id);
            command.Parameters.AddWithValue("@doc_Name", dr.Doc_Name);
            command.Parameters.AddWithValue("@hospital_id", dr.Hospital_id);
            command.ExecuteNonQuery();
            connection.Close();
        }
        public static void deleteRecord(int doct_id)
        {
            string qry = "DELETE FROM doctors WHERE doct_id = @doct_id";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("@doct_id",doct_id);
            command.ExecuteNonQuery();
        }
        public static SqlDataReader getID()
        {
            string qry = "select doct_id from doctors";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            return command.ExecuteReader();
        }
        public static SqlDataReader getRecord(int Doct_id)
        {
            string qry = "select * from doctors where doct_id = @doct_id";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("doct_id", Doct_id);
            return command.ExecuteReader();
        }
        public static void updateRecord(int doct_id,string doc_Name,int hosp_id)
        {
            string qry = "UPDATE doctors SET doc_Name = @doc_Name where doct_id = @doct_id";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddWithValue("@doct_id", doct_id);
            command.Parameters.AddWithValue("@doc_Name", doc_Name);
            command.Parameters.AddWithValue("@hospital_id", hosp_id);
            command.ExecuteNonQuery();
            connection.Close();
        }
        public static void searchData(int doct_id)
        {
            string qry = "select doct_id,doc_Name,hospital_id from doctors where doct_id=@doct_id";
            SqlConnection connection = GetConnection();
            SqlCommand command = new SqlCommand(qry, connection);
            command.CommandType = CommandType.Text;
            //SqlDataAdapter adapter = new SqlDataAdapter(command);
            //DataSet ds = new DataSet();
            command.Parameters.AddWithValue("@doct_id",doct_id);
            command.ExecuteNonQuery();

            //adapter.Fill(ds, "doctors");
            //return ds;
        }

    }
}

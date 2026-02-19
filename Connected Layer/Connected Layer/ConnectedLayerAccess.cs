using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Connected_Layer
{
    class ConnectedLayerAccess
    {
        public static SqlConnection GetConnection()
        {
            string strConnection = @"Data Source= DESKTOP-NDSNT3U\SQLEXPRESS; Initial Catalog= EMPLOYEE; Integrated Security=True;";
            SqlConnection connection = new SqlConnection(strConnection);

            try
            {
                connection.Open();
                MessageBox.Show("Connected Successfully");
            }
            catch (SqlException err)
            {
                MessageBox.Show("Connection Error: " + err.Message);
            }

            return connection;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using crud.Models;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace crud.Controllers
{
    public class UserDeleteController
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["conexionWaza"].ConnectionString;

        public void DeleteUser(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("Sp_DeleteUsers", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

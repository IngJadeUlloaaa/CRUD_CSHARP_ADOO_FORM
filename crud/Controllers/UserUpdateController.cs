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
    public class UserUpdateController
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["conexionWaza"].ConnectionString;

        public void UpdateUser(int id, string nickname, string passwd)
        {
            using (SqlConnection conn =  new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateUsers", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // add parameters
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Nickname", nickname);
                cmd.Parameters.AddWithValue("@Passwd", Encoding.UTF8.GetBytes(passwd));

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

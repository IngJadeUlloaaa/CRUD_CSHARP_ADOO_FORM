using crud.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace crud.Controllers
{
    public class UserControllers
    {

        private string connectionString = ConfigurationManager.ConnectionStrings["conexionWaza"].ConnectionString;

        public List<UserModels> GetAllUsers() 
        {
            List<UserModels> users = new List<UserModels>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_ReadUsers", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new UserModels
                    {
                        id = (int)reader["id"],
                        Nickname = reader["Nickname"].ToString(),
                        Passwd = BitConverter.ToString((byte[])reader["Passwd"]),
                        Created_at = (DateTimeOffset)reader["Created_at"]
                    });
                }
                reader.Close();
            }
            return users;
        }
    }
}

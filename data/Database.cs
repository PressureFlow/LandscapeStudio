using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LandscapeStudio.data
{
    public class Database
    {
        private readonly string connectionString = @"Server=192.168.2.1;Database=LandscapeStudioDB; Integrated Security=True; TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                    {
                        connection.Open();
                        return true;
                    }
            } catch
                {
                    return false;
                }
        }
    }
}

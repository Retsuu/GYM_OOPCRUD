using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
namespace jawFitnessCRUD.Datacon
{

    //class para sa database connection
    public class db
    {
        private static string connString =
            "server=localhost;database=oop_project;uid=root;pwd=1738;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }
    }
}

using System;
using System.Configuration; 
using MySql.Data.MySqlClient;

namespace MiTiendaSOAP.conexion
{
    public class Conexion
    {
        public MySqlConnection ObtenerConexion()
        {
            string connectionString = "Server=localhost;Database=TiendaDB;Uid=root;Pwd=;";

            // string connectionString = ConfigurationManager.ConnectionStrings["TiendaContext"].ConnectionString;

            return new MySqlConnection(connectionString);
        }
    }
}
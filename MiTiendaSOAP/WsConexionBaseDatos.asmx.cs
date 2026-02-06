using System;
using System.Web.Services;
using MySql.Data.MySqlClient;
using MiTiendaSOAP.conexion;

namespace MiTiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WsConexionBaseDatos : System.Web.Services.WebService
    {
        Conexion miConexion = new Conexion();

        [WebMethod]
        public string VerificarConexion()
        {
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    return "Conexión establecida con " + conn.Database;
                }
                catch (Exception ex)
                {
                    return "Error: " + ex.Message;
                }
            }
        }
    }
}
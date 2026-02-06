using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using MiTiendaSOAP.conexion;

namespace MiTiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WsCategorias : System.Web.Services.WebService
    {
        Conexion miConexion = new Conexion();

        [WebMethod]
        public List<CategoriaDTO> ObtenerCategorias()
        {
            List<CategoriaDTO> lista = new List<CategoriaDTO>();
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM Categorias";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lista.Add(new CategoriaDTO
                        {
                            CategoriaID = Convert.ToInt32(reader["CategoriaID"]),
                            Nombre = reader["NombreCategoria"].ToString()
                        });
                    }
                }
                catch { }
            }
            return lista;
        }

        [WebMethod]
        public string CrearCategoria(string nombre)
        {
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Categorias (NombreCategoria) VALUES (@nom)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nom", nombre);

                    cmd.ExecuteNonQuery();
                    return "Categoría creada.";
                }
                catch (Exception ex) { return "Error: " + ex.Message; }
            }
        }
    }

    public class CategoriaDTO
    {
        public int CategoriaID { 
            get; 
            set; 
        }
        public string Nombre { 
            get; 
            set; 
        }
    }
}
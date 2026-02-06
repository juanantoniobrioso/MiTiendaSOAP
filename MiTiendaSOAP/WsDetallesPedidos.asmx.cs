using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using MiTiendaSOAP.conexion;

namespace MiTiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WsDetallesPedidos : System.Web.Services.WebService
    {
        Conexion miConexion = new Conexion();

        [WebMethod]
        public List<DetalleVisualDTO> VerDetallesDePedido(int idPedido)
        {
            List<DetalleVisualDTO> lista = new List<DetalleVisualDTO>();

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    // Unimos DetallePedidos con Productos para sacar el nombre
                    string query = @"SELECT p.Nombre, d.Cantidad, d.PrecioUnitario 
                                     FROM DetallePedidos d 
                                     INNER JOIN Productos p ON d.ProductoID = p.ProductoID 
                                     WHERE d.PedidoID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPedido);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        DetalleVisualDTO detalle = new DetalleVisualDTO();
                        detalle.NombreProducto = reader["Nombre"].ToString();
                        detalle.Cantidad = Convert.ToInt32(reader["Cantidad"]);
                        detalle.Precio = Convert.ToDecimal(reader["PrecioUnitario"]);
                        detalle.Subtotal = detalle.Cantidad * detalle.Precio;

                        lista.Add(detalle);
                    }
                }
                catch { }
            }
            return lista;
        }
    }

    public class DetalleVisualDTO
    {
        public string NombreProducto { 
            get; 
            set; 
        }
        public int Cantidad { 
            get; 
            set; 
        }
        public decimal Precio { 
            get; 
            set; 
        }
        public decimal Subtotal { 
            get; 
            set; 
        }
    }
}
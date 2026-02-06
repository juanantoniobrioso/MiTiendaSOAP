using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using MySql.Data.MySqlClient;
using MiTiendaSOAP.conexion;

namespace MiTiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WsPedidos : System.Web.Services.WebService
    {
        Conexion miConexion = new Conexion();

        [WebMethod]
        public string CrearPedido(int usuarioID, List<DetallePedidoDTO> detalles)
        {
            string respuesta = "";

            // Validamos que haya algo en el carrito
            if (detalles == null || detalles.Count == 0)
                return "Error: El pedido no tiene productos.";

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                conn.Open();
                // Iniciamos la transaccion
                MySqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    string queryPedido = "INSERT INTO Pedidos (UsuarioID, FechaPedido, Estado) VALUES (@uid, NOW(), 'Pendiente'); SELECT LAST_INSERT_ID();";

                    MySqlCommand cmdPedido = new MySqlCommand(queryPedido, conn, transaccion);
                    cmdPedido.Parameters.AddWithValue("@uid", usuarioID);

                    int pedidoID = Convert.ToInt32(cmdPedido.ExecuteScalar());

                    foreach (DetallePedidoDTO item in detalles)
                    {
                        string queryDetalle = "INSERT INTO DetallePedidos (PedidoID, ProductoID, Cantidad, PrecioUnitario) " +
                                              "VALUES (@pedID, @prodID, @cant, @prec)";

                        MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle, conn, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@pedID", pedidoID);
                        cmdDetalle.Parameters.AddWithValue("@prodID", item.ProductoID);
                        cmdDetalle.Parameters.AddWithValue("@cant", item.Cantidad);
                        cmdDetalle.Parameters.AddWithValue("@prec", item.PrecioUnitario);
                        cmdDetalle.ExecuteNonQuery();

                        string queryStock = "UPDATE Productos SET Stock = Stock - @cant WHERE ProductoID = @prodID AND Stock >= @cant";
                        MySqlCommand cmdStock = new MySqlCommand(queryStock, conn, transaccion);
                        cmdStock.Parameters.AddWithValue("@cant", item.Cantidad);
                        cmdStock.Parameters.AddWithValue("@prodID", item.ProductoID);

                        int filasStock = cmdStock.ExecuteNonQuery();
                        if (filasStock == 0)
                        {
                            throw new Exception("Stock insuficiente para el producto ID: " + item.ProductoID);
                        }
                    }

                    transaccion.Commit();
                    respuesta = "Pedido creado con éxito. ID de Pedido: " + pedidoID;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    respuesta = "Error al procesar el pedido: " + ex.Message;
                }
            }
            return respuesta;
        }

        [WebMethod]
        public List<PedidoDTO> ObtenerPedidosPorUsuario(int usuarioID)
        {
            List<PedidoDTO> lista = new List<PedidoDTO>();

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT PedidoID, FechaPedido, Estado FROM Pedidos WHERE UsuarioID = @uid ORDER BY FechaPedido DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@uid", usuarioID);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        PedidoDTO p = new PedidoDTO();
                        p.PedidoID = Convert.ToInt32(reader["PedidoID"]);
                        p.Fecha = Convert.ToDateTime(reader["FechaPedido"]);
                        p.Estado = reader["Estado"].ToString();
                        lista.Add(p);
                    }
                }
                catch { }
            }
            return lista;
        }

        [WebMethod]
        public string ActualizarEstadoPedido(int pedidoID, string nuevoEstado)
        {
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Pedidos SET Estado = @est WHERE PedidoID = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@est", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", pedidoID);

                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0 ? "Estado actualizado correctamente." : "Pedido no encontrado.";
                }
                catch (Exception ex)
                {
                    return "Error al actualizar: " + ex.Message;
                }
            }
        }
    }

    public class DetallePedidoDTO
    {
        public int ProductoID { 
            get; 
            set; 
        }
        public int Cantidad { 
            get; 
            set; 
        }
        public decimal PrecioUnitario { 
            get; 
            set; 
        }
    }

    public class PedidoDTO
    {
        public int PedidoID { 
            get; 
            set; 
        }
        public DateTime Fecha { 
            get; 
            set; 
        }
        public string Estado { 
            get; 
            set; 
        }
    }
}

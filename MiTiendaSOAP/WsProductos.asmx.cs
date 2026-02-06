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
    public class WsProductos : System.Web.Services.WebService
    {
        Conexion miConexion = new Conexion();
        
        [WebMethod]
        public List<ProductoDTO> ObtenerProductos()
        {
            List<ProductoDTO> listaProductos = new List<ProductoDTO>();

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT p.ProductoID, p.Nombre, p.Descripción, p.Precio, p.Stock, c.NombreCategoria " +
                                   "FROM Productos p " +
                                   "LEFT JOIN Categorias c ON p.CategoriaID = c.CategoriaID";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ProductoDTO prod = new ProductoDTO();
                        prod.ProductoID = Convert.ToInt32(reader["ProductoID"]);
                        prod.Nombre = reader["Nombre"].ToString();
                        prod.Descripcion = reader["Descripción"].ToString();
                        prod.Precio = Convert.ToDecimal(reader["Precio"]);
                        prod.Stock = Convert.ToInt32(reader["Stock"]);
                        prod.Categoria = reader["NombreCategoria"].ToString();

                        listaProductos.Add(prod);
                    }
                }
                catch (Exception)
                {
                }
            }
            return listaProductos;
        }

        [WebMethod]
        public string CrearProducto(string nombre, string descripcion, decimal precio, int stock, int categoriaID)
        {
            string respuesta = "";

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Productos (Nombre, Descripción, Precio, Stock, CategoriaID) " +
                                   "VALUES (@nom, @desc, @pre, @stk, @cat)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nom", nombre);
                    cmd.Parameters.AddWithValue("@desc", descripcion);
                    cmd.Parameters.AddWithValue("@pre", precio);
                    cmd.Parameters.AddWithValue("@stk", stock);
                    cmd.Parameters.AddWithValue("@cat", categoriaID);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                        respuesta = "Producto creado exitosamente.";
                    else
                        respuesta = "No se pudo crear el producto.";
                }
                catch (Exception ex)
                {
                    respuesta = "Error al crear producto: " + ex.Message;
                }
            }
            return respuesta;
        }

        [WebMethod]
        public List<ProductoDTO> BuscarProducto(string textoBusqueda)
        {
            List<ProductoDTO> lista = new List<ProductoDTO>();
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM Productos WHERE Nombre LIKE @texto";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@texto", "%" + textoBusqueda + "%");

                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ProductoDTO prod = new ProductoDTO();
                        prod.ProductoID = Convert.ToInt32(reader["ProductoID"]);
                        prod.Nombre = reader["Nombre"].ToString();
                        prod.Descripcion = reader["Descripción"].ToString();
                        prod.Precio = Convert.ToDecimal(reader["Precio"]);
                        prod.Stock = Convert.ToInt32(reader["Stock"]);
                        lista.Add(prod);
                    }
                }
                catch { }
            }
            return lista;
        }

        [WebMethod]
        public string EliminarProducto(int idProducto)
        {
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Productos WHERE ProductoID = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0 ? "Producto eliminado." : "No se encontró el producto.";
                }
                catch (Exception ex)
                {
                    return "Error al eliminar: " + ex.Message;
                }
            }
        }

        [WebMethod]
        public string ActualizarProducto(int productoID, string nombre, decimal precio, int stock)
        {
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Productos SET Nombre = @nom, Precio = @pre, Stock = @stk WHERE ProductoID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nom", nombre);
                    cmd.Parameters.AddWithValue("@pre", precio);
                    cmd.Parameters.AddWithValue("@stk", stock);
                    cmd.Parameters.AddWithValue("@id", productoID);

                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0 ? "Producto actualizado correctamente." : "No se encontró el producto.";
                }
                catch (Exception ex)
                {
                    return "Error al actualizar: " + ex.Message;
                }
            }
        }
    }

    public class ProductoDTO
    {
        public int ProductoID { 
            get; 
            set; 
        }
        public string Nombre { 
            get; 
            set; 
        }
        public string Descripcion { 
            get; 
            set; 
        }
        public decimal Precio { 
            get; 
            set; 
        }
        public int Stock { 
            get; 
            set; 
        }
        public string Categoria { 
            get; 
            set; 
        }
    }
}

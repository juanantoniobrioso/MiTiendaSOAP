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
    public class WsUsuarios : System.Web.Services.WebService
    {
        // Instancia de tu clase ayudante
        Conexion miConexion = new Conexion();

        [WebMethod]
        public string ValidarUsuario(string usuario, string password)
        {
            string respuesta = "Error: Credenciales inválidas";

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    // Consulta segura con parámetros
                    string query = "SELECT UsuarioID, Nombre FROM Usuarios WHERE NombreUsuario = @u AND Contraseña = @p";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@u", usuario);
                    cmd.Parameters.AddWithValue("@p", password);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        respuesta = "Login Exitoso. Bienvenido " + reader["Nombre"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    respuesta = "Error de conexión: " + ex.Message;
                }
            }
            return respuesta;
        }

        [WebMethod]
        public string RegistrarUsuario(string nombreUsuario, string contrasena, string nombre, string apellido, string email)
        {
            string respuesta = "";

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Usuarios (NombreUsuario, Contraseña, Nombre, Apellido, Email, FechaRegistro) " +
                                   "VALUES (@user, @pass, @nom, @ape, @mail, NOW())";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", nombreUsuario);
                    cmd.Parameters.AddWithValue("@pass", contrasena);
                    cmd.Parameters.AddWithValue("@nom", nombre);
                    cmd.Parameters.AddWithValue("@ape", apellido);
                    cmd.Parameters.AddWithValue("@mail", email);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        respuesta = "Usuario registrado correctamente.";
                    }
                    else
                    {
                        respuesta = "No se pudo registrar el usuario.";
                    }
                }
                catch (MySqlException ex)
                {
                    // El error 1062 es "Duplicate entry" (clave duplicada)
                    if (ex.Number == 1062)
                    {
                        respuesta = "Error: El nombre de usuario o el email ya están registrados.";
                    }
                    else
                    {
                        respuesta = "Error de base de datos: " + ex.Message;
                    }
                }
                catch (Exception ex)
                {
                    respuesta = "Error general: " + ex.Message;
                }
            }
            return respuesta;
        }

        [WebMethod]
        public string EliminarUsuario(int usuarioID)
        {
            string respuesta = "";

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM Usuarios WHERE UsuarioID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", usuarioID);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        respuesta = "Usuario eliminado correctamente.";
                    }
                    else
                    {
                        respuesta = "No se encontró ningún usuario con ese ID.";
                    }
                }
                catch (MySqlException ex)
                {
                    // Esto es para cuando alguien intente borrar un usuario que tenga un pedido
                    if (ex.Number == 1451)
                    {
                        respuesta = "Error: No se puede eliminar al usuario porque tiene pedidos registrados.";
                    }
                    else
                    {
                        respuesta = "Error de base de datos: " + ex.Message;
                    }
                }
                catch (Exception ex)
                {
                    respuesta = "Error general: " + ex.Message;
                }
            }
            return respuesta;
        }

        [WebMethod]
        public string ActualizarUsuario(int usuarioID, string nombreUsuario, string contraseña, string nombre, string apellido, string email)
        {
            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();

                    string query = @"UPDATE Usuarios 
                             SET 
                                 NombreUsuario = IF(@user = '', NombreUsuario, @user), 
                                 Contraseña    = IF(@pass = '', Contraseña, @pass), 
                                 Nombre        = IF(@nom  = '', Nombre, @nom),       
                                 Apellido      = IF(@ape  = '', Apellido, @ape), 
                                 Email         = IF(@mail = '', Email, @mail) 
                             WHERE UsuarioID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@user", nombreUsuario);
                    cmd.Parameters.AddWithValue("@pass", contraseña);
                    cmd.Parameters.AddWithValue("@nom", nombre);
                    cmd.Parameters.AddWithValue("@ape", apellido);
                    cmd.Parameters.AddWithValue("@mail", email);
                    cmd.Parameters.AddWithValue("@id", usuarioID);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        return "Usuario actualizado correctamente.";
                    }
                    else
                    {
                        return "Error: No se encontró ningún usuario con ese ID.";
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062) return "Error: El nombre de usuario o email ya existe.";
                    return "Error de base de datos: " + ex.Message;
                }
                catch (Exception ex)
                {
                    return "Error general: " + ex.Message;
                }
            }
        }

        [WebMethod]
        public List<UsuarioDTO> ObtenerUsuarios()
        {
            List<UsuarioDTO> listaUsuarios = new List<UsuarioDTO>();

            using (MySqlConnection conn = miConexion.ObtenerConexion())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT UsuarioID, NombreUsuario, Nombre, Apellido, Email, FechaRegistro FROM Usuarios";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        UsuarioDTO user = new UsuarioDTO();

                        user.UsuarioID = Convert.ToInt32(reader["UsuarioID"]);
                        user.NombreUsuario = reader["NombreUsuario"].ToString();
                        user.Nombre = reader["Nombre"].ToString();
                        user.Apellido = reader["Apellido"].ToString();
                        user.Email = reader["Email"].ToString();
                        user.FechaRegistro = reader["FechaRegistro"].ToString();

                        listaUsuarios.Add(user);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message); 
                }
            }
            return listaUsuarios;
        }

        public class UsuarioDTO
        {
            public int UsuarioID { 
                get; 
                set; 
            }
            public string NombreUsuario { 
                get; 
                set; 
            }
            public string Nombre { 
                get; 
                set; 
            }
            public string Apellido { 
                get; 
                set; 
            }
            public string Email { 
                get; 
                set; 
            }
            public string FechaRegistro { 
                get; 
                set; 
            }
        }
    }
}
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using MisConsultas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace MisConsultas.Data_Acess_Object
{
    public class UsersDAO: Conexion
    {
               
        public Users ObtenerUsuario(int id)
        {
            string query = "SELECT * FROM Users WHERE IdUsers=@Id";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@Id", id);

                conexion.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Users()
                    {
                        IdUsers = Convert.ToInt32(reader["IdUsers"]),
                        IdMethod = Convert.ToInt32(reader["IdMethod"]),
                        Firstname = reader["Firstname"].ToString(),
                        Lastname = reader["Lastname"].ToString(),
                        Email = reader["Email"].ToString(),
                        cellphone = reader["cellphone"].ToString(),
                        PasswordHash = reader["PasswordHash"].ToString(),
                        UserImage = reader["UserImage"].ToString(),
                        Suscrito = Convert.ToInt32(reader["Suscrito"])
                    };
                }
            }

            return null;
        }

        public string EncriptarContrasenaConSimbolos(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
        public Users ValidarNombreUsuario(string email, string password)
        {
            string query = "SELECT Email, PasswordHash FROM Users WHERE Email = @Email;";
            using (SqlConnection conexion = ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.CommandType = CommandType.Text;
                    comando.Parameters.AddWithValue("@Email", email);
                    try
                    {
                        conexion.Open();
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string passwordEncriptadaIngresada = EncriptarContrasenaConSimbolos(password);
                                string? passwordGuardadaEnBD = reader["PasswordHash"].ToString();
                                if (passwordGuardadaEnBD == passwordEncriptadaIngresada)
                                {
                                    bool estaActivo = Convert.ToBoolean(reader["Active"]);
                                    if (!estaActivo)
                                    {
                                        throw new Exception("UsuarioInactivo");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Contraseña Incorrecta");
                                    throw new Exception("ContrasenaIncorrecta");
                                }
                            }
                            else
                            {
                                throw new Exception("UsuarioNoExiste");
                            }
                        }
                    }
                    catch
                    {

                    }
                }
            }
            return null;
        }
        
        public Users ValidarLogin(string correo, string password)
        {
            string query =
            @"SELECT *

            FROM Users

            WHERE Email=@Email";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@Email", correo);

                conexion.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string hash = EncriptarContrasenaConSimbolos(password);

                    if (reader["PasswordHash"].ToString() == hash)
                    {
                        return new Users()
                        {
                            IdUsers = Convert.ToInt32(reader["IdUsers"]),
                            IdMethod = Convert.ToInt32(reader["IdMethod"]),
                            Firstname = reader["Firstname"].ToString(),
                            Lastname = reader["Lastname"].ToString(),
                            Email = reader["Email"].ToString(),
                            cellphone = reader["cellphone"].ToString(),
                            UserImage = reader["UserImage"].ToString(),
                            Suscrito = Convert.ToInt32(reader["Suscrito"])
                        };
                    }
                }

                return null;
            }
        }

        public int AgregarUsuario(Users usuario)
        {
            string query =
            @"INSERT INTO Users
            (
                IdMethod,
                Firstname,
                Lastname,
                Email,
                cellphone,
                PasswordHash,
                UserImage,
                Suscrito
            )

            VALUES
            (
                @IdMethod,
                @Firstname,
                @Lastname,
                @Email,
                @Cellphone,
                @PasswordHash,
                @UserImage,
                @Suscrito
            );

            SELECT SCOPE_IDENTITY();";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand command = new SqlCommand(query, conexion);

                command.Parameters.AddWithValue("@IdMethod", usuario.IdMethod);
                command.Parameters.AddWithValue("@Firstname", usuario.Firstname);
                command.Parameters.AddWithValue("@Lastname", usuario.Lastname);
                command.Parameters.AddWithValue("@Email", usuario.Email);
                command.Parameters.AddWithValue("@Cellphone", usuario.cellphone);

                command.Parameters.AddWithValue("@PasswordHash",
                    EncriptarContrasenaConSimbolos(usuario.PasswordHash));

                command.Parameters.AddWithValue("@UserImage",
                    string.IsNullOrEmpty(usuario.UserImage)
                    ? (object)DBNull.Value
                    : usuario.UserImage);

                command.Parameters.AddWithValue("@Suscrito", usuario.Suscrito);

                conexion.Open();
                command.ExecuteNonQuery();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public bool ActualizarUsuario(Users usuario)
        {
            string query =
            @"UPDATE Users

            SET

            IdMethod=@IdMethod,
            Firstname=@Firstname,
            Lastname=@Lastname,
            Email=@Email,
            cellphone=@Cellphone,
            UserImage=@UserImage,
            Suscrito=@Suscrito

            WHERE IdUsers=@Id";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@Id", usuario.IdUsers);
                cmd.Parameters.AddWithValue("@IdMethod", usuario.IdMethod);
                cmd.Parameters.AddWithValue("@Firstname", usuario.Firstname);
                cmd.Parameters.AddWithValue("@Lastname", usuario.Lastname);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);
                cmd.Parameters.AddWithValue("@Cellphone", usuario.cellphone);
                cmd.Parameters.AddWithValue("@UserImage", usuario.UserImage);
                cmd.Parameters.AddWithValue("@Suscrito", usuario.Suscrito);

                conexion.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Users> ObtenerUsuarios()
        {
            List<Users> lista = new List<Users>();

            string query = "SELECT * FROM Users";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                conexion.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Users()
                    {
                        IdUsers = Convert.ToInt32(reader["IdUsers"]),
                        IdMethod = Convert.ToInt32(reader["IdMethod"]),
                        Firstname = reader["Firstname"].ToString(),
                        Lastname = reader["Lastname"].ToString(),
                        Email = reader["Email"].ToString(),
                        cellphone = reader["cellphone"].ToString(),
                        UserImage = reader["UserImage"].ToString(),
                        Suscrito = Convert.ToInt32(reader["Suscrito"])
                    });
                }
            }

            return lista;
        }

        public bool ExisteCorreo(string email)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@Email", email);

                conexion.Open();

                int cantidad = (int)cmd.ExecuteScalar();

                return cantidad > 0;
            }
        }

    }

}

    


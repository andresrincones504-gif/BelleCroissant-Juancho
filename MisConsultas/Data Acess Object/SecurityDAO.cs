using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace MisConsultas.Data_Acess_Object
{
    public class SecurityDAO: Conexion
    {
        public void AgregarSeguridad(int idUser,int idQuestion,string respuesta)
        {
            string query =
            @"INSERT INTO Security
            (
                IdUser,
                IdQuestion,
                AnswerHash
            )

            VALUES
            (
                @IdUser,
                @IdQuestion,
                @AnswerHash
            )";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@IdUser", idUser);

                cmd.Parameters.AddWithValue("@IdQuestion", idQuestion);

                cmd.Parameters.AddWithValue("@AnswerHash",
                    EncriptarContrasenaConSimbolos(respuesta));

                conexion.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public List<Security> MostrarDatos()
        {
            List<Security> list = new List<Security>();
            using (SqlConnection conect = ObtenerConexion())
            {
                conect.Open();
                string consulta = "select Users.Email, SecurityQuestions.Question, AnswerHash from Security\r\ninner join Users \r\non  Users.IdUsers = Security.IdUser\r\ninner join SecurityQuestions\r\non SecurityQuestions.IdQuestion = Security.IdQuestion;";

                using (SqlCommand comando = new SqlCommand(consulta, conect))
                {
                    comando.CommandType = CommandType.Text;
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Security seguridad = new Security
                            {
                                Usuario = reader["Email"].ToString(),
                                Pregunta = reader["Question"].ToString(),
                                Respuesta = reader["AnswerHash"].ToString(),
                            };
                            list.Add(seguridad);
                        }

                    }
                }
            }
            return list;
        }

        public object EncriptarContrasenaConSimbolos(string respuesta)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(respuesta));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}

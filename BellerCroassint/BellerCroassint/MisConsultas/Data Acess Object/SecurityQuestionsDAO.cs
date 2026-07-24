using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MisConsultas.Data_Acess_Object
{
    public class SecurityQuestionsDAO : Conexion
    {
        public List<SecurityQuestions> ObtenerPreguntas()
        {
            List<SecurityQuestions> lista = new List<SecurityQuestions>();

            string query = "SELECT * FROM SecurityQuestions";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                conexion.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new SecurityQuestions()
                    {
                        IdQuestion = Convert.ToInt32(reader["IdQuestion"]),
                        Question = reader["Question"].ToString()
                    });
                }
            }

            return lista;
        }


        public bool ValidarRespuesta(string email, string respuesta)
        {
            string query = @"
                SELECT AnswerHash
                FROM Security S
                INNER JOIN Users U
                    ON U.IdUsers=S.IdUser
                WHERE U.Email=@Email";

            using (SqlConnection conexion = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@Email", email);

                conexion.Open();

                object resultado = cmd.ExecuteScalar();

                if (resultado == null)
                    return false;

                string hashBD = resultado.ToString();

                string hashIngresado = EncriptarContrasenaConSimbolos(respuesta).ToString();

                return hashBD == hashIngresado;
            }
        }

        private object EncriptarContrasenaConSimbolos(string respuesta)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(respuesta));
                return Convert.ToBase64String(bytes);
            }
        }


    }
}

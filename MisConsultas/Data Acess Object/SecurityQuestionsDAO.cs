using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace MisConsultas.Data_Acess_Object
{
    public class SecurityQuestionsDAO: Conexion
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
    }
}

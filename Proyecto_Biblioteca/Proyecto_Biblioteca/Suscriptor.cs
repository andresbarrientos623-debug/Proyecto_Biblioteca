using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Proyecto_Biblioteca
{
    internal class Suscriptor
    {
        public int Documento { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }

        Conexion cn = new Conexion();

        public Suscriptor() { }

        public Suscriptor(int codigo, string nombre, string telefono)
        {
            Documento = codigo;
            Nombre = nombre;
            Direccion = telefono;
        }

        public List<Suscriptor> ObtenerSuscriptores()
        {
            var lista = new List<Suscriptor>();

            using (var con = cn.Conectar())
            {
                con.Open();
                string query = "SELECT documento, nombre, direccion FROM suscriptores";

                using (var cmd = new SqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Suscriptor(
                            Convert.ToInt32(dr["documento"]),
                            dr["nombre"].ToString(),
                            dr["direccion"].ToString()
                        ));
                    }
                }
            }

            return lista;
        }
    }
}

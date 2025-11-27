using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Proyecto_Biblioteca
{
    internal class Libro
    {
        public int Codigo { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }

        Conexion cn = new Conexion();

        public Libro(int codigo, string titulo, string autor)
        {
            Codigo = codigo;
            Titulo = titulo;
            Autor = autor;
        }

        public Libro() { }

        public List<Libro> ObtenerLibros()
        {
            var lista = new List<Libro>();
            using (var con = cn.Conectar())
            {
                con.Open();
                const string query = "SELECT codigo, titulo, autor FROM libros";
                using (var cmd = new SqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Libro(
                            Convert.ToInt32(dr["codigo"]),
                            dr["titulo"].ToString(),
                            dr["autor"].ToString()
                        ));
                    }
                }
            }
            return lista;
        }
    }
}

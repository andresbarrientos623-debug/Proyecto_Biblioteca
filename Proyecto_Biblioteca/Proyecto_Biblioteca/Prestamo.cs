using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Proyecto_Biblioteca
{
    internal class Prestamo
    {
        public int DocSuscriptor { get; set; }
        public int CodigoLibro { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        Conexion cn = new Conexion();

        public Prestamo() { }

        public Prestamo(int codS, int codL, DateTime fecha, DateTime? fechaDev)
        {
            DocSuscriptor = codS;
            CodigoLibro = codL;
            FechaPrestamo = fecha;
            FechaDevolucion = fechaDev;
        }

        
        public List<Prestamo> ObtenerPrestamos()
        {
            var lista = new List<Prestamo>();

            using (var con = cn.Conectar())
            {
                con.Open();
                string query =
                    "SELECT docsuscriptor, codigolibro, fechaprestamo, fechadevolucion FROM prestamos";

                using (var cmd = new SqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Prestamo(
                            Convert.ToInt32(dr["docsuscriptor"]),
                            Convert.ToInt32(dr["codigolibro"]),
                            Convert.ToDateTime(dr["fechaprestamo"]),
                            dr["fechadevolucion"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["fechadevolucion"])
                        ));
                    }
                }
            }

            return lista;
        }

     
        
        public List<Prestamo> ObtenerPrestamosVigentes()
        {
            var lista = new List<Prestamo>();

            using (var con = cn.Conectar())
            {
                con.Open();
                string query =
                    "SELECT docsuscriptor, codigolibro, fechaprestamo, fechadevolucion " +
                    "FROM prestamos WHERE fechadevolucion IS NULL";

                using (var cmd = new SqlCommand(query, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Prestamo(
                            Convert.ToInt32(dr["docsuscriptor"]),
                            Convert.ToInt32(dr["codigolibro"]),
                            Convert.ToDateTime(dr["fechaprestamo"]),
                            null
                        ));
                    }
                }
            }

            return lista;
        }
    }
}
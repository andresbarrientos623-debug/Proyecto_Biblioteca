using System.Data.SqlClient;

namespace Proyecto_Biblioteca
{
    internal class Conexion
    {
        public SqlConnection Conectar()
        {
            string servidor = @"DESKTOP-JRSHH7L\SQLEXPRESS";
            string baseDatos = "Biblioteca_BD";

            string cadena = $"Server={servidor};Database={baseDatos};Trusted_Connection=True;";

            SqlConnection con = new SqlConnection(cadena);
            return con; 
        }
    }
}

using System;
using System.Data;
using System.Data.Odbc;

namespace CapaNegocio
{
    public class CN_Usuarios
    {
        public string VerificarLogin(string usuario, string password)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection("Dsn=controlempleados"))
                {
                    conn.Open();
                    string query = "SELECT tipo_usuario FROM usuarios WHERE username = ? AND password = ? AND estado = 1";

                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@password", password);

                        object result = cmd.ExecuteScalar();
                        return result?.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar login: " + ex.Message);
            }
        }
    }
}

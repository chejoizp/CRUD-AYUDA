using System;
using System.Data;
using System.Data.Odbc;

namespace CapaDatos
{
    public class CD_RegistroEmpleados
    {
        private CD_Conexion conexion = new CD_Conexion();

        // Método para mostrar todos los registros de empleados
        public DataTable MostrarRegistros()
        {
            DataTable tabla = new DataTable();
            OdbcConnection conn = null;

            try
            {
                conn = conexion.AbrirConexion();

                // Consulta que une empleados con sus registros
                string consulta = @"
                    SELECT 
                        r.codigo_registro,
                        e.codigo_empleado,
                        e.nombre_completo,
                        r.fecha_registro,
                        r.hora_entrada,
                        r.hora_salida,
                        r.total_de_horas,
                        r.estado
                    FROM registro_empleados r
                    INNER JOIN empleados e ON r.codigo_empleado = e.codigo_empleado
                    WHERE r.estado = 1
                    ORDER BY r.fecha_registro DESC, r.hora_entrada DESC";

                using (OdbcCommand comando = new OdbcCommand(consulta, conn))
                using (OdbcDataAdapter da = new OdbcDataAdapter(comando))
                {
                    da.Fill(tabla);
                }
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al mostrar registros: " + ex.Message);
            }
            finally
            {
                if (conn != null)
                    conexion.CerrarConexion(conn);
            }
        }
    }
}

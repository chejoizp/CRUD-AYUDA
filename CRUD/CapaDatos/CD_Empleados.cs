using System;
using System.Data;
using System.Data.Odbc;

namespace CapaDatos
{
    public class CD_Empleados
    {
        private CD_Conexion conexion = new CD_Conexion();

        public DataTable MostrarEmpleados()
        {
            DataTable tabla = new DataTable();
            OdbcConnection conn = null;

            try
            {
                conn = conexion.AbrirConexion();
                string consulta = "SELECT codigo_empleado, nombre_completo, puesto, departamento FROM empleados WHERE estado = 1";

                using (OdbcCommand comando = new OdbcCommand(consulta, conn))
                using (OdbcDataAdapter da = new OdbcDataAdapter(comando))
                {
                    da.Fill(tabla);
                }
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al mostrar empleados: " + ex.Message);
            }
            finally
            {
                if (conn != null)
                    conexion.CerrarConexion(conn);
            }
        }

        // SOLO 3 PARÁMETROS - MySQL genera el código automáticamente
        public void InsertarEmpleado(string nombre, string puesto, string departamento)
        {
            OdbcConnection conn = null;

            try
            {
                conn = conexion.AbrirConexion();
                string consulta = @"INSERT INTO empleados 
                                  (nombre_completo, puesto, departamento, estado) 
                                  VALUES (?, ?, ?, 1)";

                using (OdbcCommand comando = new OdbcCommand(consulta, conn))
                {
                    comando.Parameters.AddWithValue("?", nombre);
                    comando.Parameters.AddWithValue("?", puesto);
                    comando.Parameters.AddWithValue("?", departamento);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar empleado: " + ex.Message);
            }
            finally
            {
                if (conn != null)
                    conexion.CerrarConexion(conn);
            }
        }

        public void EditarEmpleado(int codigo, string nombre, string puesto, string departamento)
        {
            OdbcConnection conn = null;

            try
            {
                conn = conexion.AbrirConexion();
                string consulta = @"UPDATE empleados 
                                  SET nombre_completo = ?, puesto = ?, departamento = ? 
                                  WHERE codigo_empleado = ?";

                using (OdbcCommand comando = new OdbcCommand(consulta, conn))
                {
                    comando.Parameters.AddWithValue("?", nombre);
                    comando.Parameters.AddWithValue("?", puesto);
                    comando.Parameters.AddWithValue("?", departamento);
                    comando.Parameters.AddWithValue("?", codigo);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar empleado: " + ex.Message);
            }
            finally
            {
                if (conn != null)
                    conexion.CerrarConexion(conn);
            }
        }

        public void EliminarEmpleado(int codigo)
        {
            OdbcConnection conn = null;

            try
            {
                conn = conexion.AbrirConexion();
                string consulta = "DELETE FROM empleados WHERE codigo_empleado = ?";

                using (OdbcCommand comando = new OdbcCommand(consulta, conn))
                {
                    comando.Parameters.AddWithValue("?", codigo);

                    int resultado = comando.ExecuteNonQuery();
                    if (resultado == 0)
                        throw new Exception("No se encontró el empleado para eliminar");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar empleado: " + ex.Message);
            }
            finally
            {
                if (conn != null)
                    conexion.CerrarConexion(conn);
            }
        }
    }
}

using System;
using System.Data;
using System.Data.Odbc;

namespace CapaNegocio
{
    public class CN_Empleados
    {
        private string connectionString = "Dsn=controlempleados";

        // MÉTODO PARA MOSTRAR EMPLEADOS
        public DataTable MostrarEmpleados()
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM empleados";

                    OdbcDataAdapter da = new OdbcDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar empleados: " + ex.Message);
            }
        }

        // MÉTODO PARA MOSTRAR BITÁCORA
        public DataTable MostrarBitacora()
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                   usuario, 
                                   accion, 
                                   fecha_hora, 
                                   detalles,
                                   codigo_empleado
                                   FROM bitacora_empleados 
                                   ORDER BY fecha_hora DESC";

                    OdbcDataAdapter da = new OdbcDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar bitácora: " + ex.Message);
            }
        }

        // MÉTODO PARA REGISTRAR EN BITÁCORA
        private void RegistrarBitacora(string usuario, string accion, int codigoEmpleado, string detalles)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO bitacora_empleados 
                               (usuario, accion, codigo_empleado, detalles) 
                               VALUES (?, ?, ?, ?)";

                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@accion", accion);
                        cmd.Parameters.AddWithValue("@codigo_empleado", codigoEmpleado);
                        cmd.Parameters.AddWithValue("@detalles", detalles);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en bitácora: " + ex.Message);
            }
        }

        // MÉTODO INSERTAR EMPLEADO
        public void InsertarEmpleado(string nombre, string puesto, string departamento, string usuario)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO empleados (nombre_completo, puesto, departamento) VALUES (?, ?, ?)";

                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@puesto", puesto);
                        cmd.Parameters.AddWithValue("@departamento", departamento);

                        cmd.ExecuteNonQuery();

                        // Obtener el ID del empleado insertado
                        cmd.CommandText = "SELECT LAST_INSERT_ID()";
                        int codigoEmpleado = Convert.ToInt32(cmd.ExecuteScalar());

                        // Registrar en bitácora
                        string detalles = $"Nuevo empleado: {nombre}, Puesto: {puesto}, Depto: {departamento}";
                        RegistrarBitacora(usuario, "INSERT", codigoEmpleado, detalles);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar empleado: " + ex.Message);
            }
        }

        // MÉTODO EDITAR EMPLEADO
        public void EditarEmpleado(string idEmpleado, string nombre, string puesto, string departamento, string usuario)
        {
            try
            {
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE empleados SET nombre_completo = ?, puesto = ?, departamento = ? WHERE codigo_empleado = ?";

                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@puesto", puesto);
                        cmd.Parameters.AddWithValue("@departamento", departamento);
                        cmd.Parameters.AddWithValue("@id", idEmpleado);

                        cmd.ExecuteNonQuery();

                        // Registrar en bitácora
                        string detalles = $"Empleado actualizado: {nombre}, Puesto: {puesto}, Depto: {departamento}";
                        RegistrarBitacora(usuario, "UPDATE", Convert.ToInt32(idEmpleado), detalles);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar empleado: " + ex.Message);
            }
        }

        // MÉTODO ELIMINAR EMPLEADO
        public void EliminarEmpleado(string idEmpleado, string usuario)
        {
            try
            {
                // Primero obtener datos del empleado antes de eliminar
                string nombreEmpleado = "";
                using (OdbcConnection conn = new OdbcConnection(connectionString))
                {
                    conn.Open();
                    string querySelect = "SELECT nombre_completo FROM empleados WHERE codigo_empleado = ?";
                    using (OdbcCommand cmd = new OdbcCommand(querySelect, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idEmpleado);
                        nombreEmpleado = cmd.ExecuteScalar()?.ToString();
                    }

                    // Ahora eliminar
                    string queryDelete = "DELETE FROM empleados WHERE codigo_empleado = ?";
                    using (OdbcCommand cmd = new OdbcCommand(queryDelete, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idEmpleado);
                        cmd.ExecuteNonQuery();

                        // Registrar en bitácora
                        string detalles = $"Empleado eliminado: {nombreEmpleado}";
                        RegistrarBitacora(usuario, "DELETE", Convert.ToInt32(idEmpleado), detalles);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar empleado: " + ex.Message);
            }
        }
    }
}
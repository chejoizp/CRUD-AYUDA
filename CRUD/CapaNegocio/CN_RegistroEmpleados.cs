using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class CN_RegistroEmpleados
    {
        private CD_RegistroEmpleados objetoCD = new CD_RegistroEmpleados();

        // Método para obtener la lista de registros
        public DataTable MostrarRegistros()
        {
            DataTable tabla = new DataTable();
            try
            {
                tabla = objetoCD.MostrarRegistros();
                return tabla;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en capa de negocio al mostrar registros: " + ex.Message);
            }
        }
    }
}

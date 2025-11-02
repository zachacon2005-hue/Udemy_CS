using System;
using capaEntidad;
using System.Windows.Forms;
using capaDatos;
using System.Data;

namespace capaNegocio
{
    public class CNCliente
    {
        CDCliente cDCliente = new CDCliente();
        // se realiza los mensajes que se debe mostrar con condicionales
        // la cual son procesos obligatorios que el usuario debe hacer
        public bool ValidarDatos(CECliente cliente)
        {
            //validacion de campos obligatorios

            bool Resultado = true;
            if(cliente.Nombre == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("EL NOMBRE ES OBLIGATORIO");
            }
            if (cliente.Apellido == string.Empty)
            {
                Resultado = false;
                MessageBox.Show("EL APELLIDO ES OBLIGATORIO");
            }

            if (cliente.Foto == null)
            {
                Resultado = false;
                MessageBox.Show("LA FOTO ES OBLIGATORIA");
            }
            return Resultado;
        }
        public void PruebaMySql()
        {
            cDCliente.PruebaConexion();
        }
        public void CreaCliente(CECliente cE)
        {
            cDCliente.Crear(cE);
        }
        public void EditarCliente(CECliente cE)
        {
            cDCliente.Editar(cE);
        }
        public void EliminarCliente(CECliente cE)
        {
            cDCliente.Eliminar(cE);
        }

        public DataSet ObtenerDatos()
        {
            return cDCliente.Listar();
        }

    }
}

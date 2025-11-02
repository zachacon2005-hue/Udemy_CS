using capaEntidad;
using capaDatos;
using capaNegocio; //importar la capa de negocio 
using capaPresentacion;

namespace capaPresentacion
{
    public partial class frClientes : Form
    {
        CNCliente cNCliente = new CNCliente();
        public frClientes()
        {
            InitializeComponent();
        }

        private void frClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
        private void CargarDatos()
        {
            gridDatos.DataSource = cNCliente.ObtenerDatos().Tables["tbl"];
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //se realiza el proceso de funcionamiento del bonton "nuevo" que se aprecia 
        // en la capaPresentacion tendra como funcionla de guardar las acciones de introducir 
        //la informacion en la base de datos.
        private void dtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarForm();
        }

        private void LimpiarForm()
        {
            txtId.Value = 0;
            txtNombre.Text = string.Empty; //obtiene el nombre del TexBox
            txtApellido.Text = string.Empty;//obtiene el apellido del TexBox
            picFoto.Image = null;
        }

        //se realiza el proceso de funcionamiento del boton que nos permite seleccionar la imagen

        private void lnkFoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofdFoto.FileName = string.Empty;
            ofdFoto.ShowDialog();

            if (ofdFoto.ShowDialog() == DialogResult.OK)
            {
                picFoto.Load(ofdFoto.FileName);
            }
            ofdFoto.FileName = string.Empty;
        }

        // se realiza el proceso de funcion del boton de guardar 
        private void dtnGuardar_Click(object sender, EventArgs e)
        {
            bool Resultado;
            CECliente cECliente = new CECliente();
            cECliente.Id = (int)txtId.Value;
            cECliente.Nombre = txtNombre.Text;
            cECliente.Apellido = txtApellido.Text;
            cECliente.Foto = picFoto.ImageLocation;

            Resultado = cNCliente.ValidarDatos(cECliente);

            if (Resultado == false)
            {
                return;

            }

            if (cECliente.Id == 0)
            {
                cNCliente.CreaCliente(cECliente);
            }
            else
            {
                cNCliente.EditarCliente(cECliente);
            }
                
            CargarDatos();
            LimpiarForm();
        }

        //eliminacion de registro

        private void dtnEliminar_Click(object sender, EventArgs e)
        {
            if(txtId.Value == 0) return;
            

            if(MessageBox.Show("¿DESEAS ELIMINAR EL REGISTRO?","Titulo",MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {                                        
                CECliente cE = new CECliente();
                cE.Id = (int)txtId.Value;
                cNCliente.EliminarCliente(cE);
                CargarDatos();
                LimpiarForm();
            }
        }

        //Metodo para limpiar los campos del formulario 

        private void gridDatos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Value = (int)gridDatos.CurrentRow.Cells["id"].Value;
            txtNombre.Text = gridDatos.CurrentRow.Cells["nombre"].Value.ToString();
            txtApellido.Text = gridDatos.CurrentRow.Cells["apellido"].Value.ToString();
            picFoto.Load(gridDatos.CurrentRow.Cells["foto"].Value.ToString());
        }

        private void gridDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

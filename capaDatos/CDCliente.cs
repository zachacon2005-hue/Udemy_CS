using System;
using MySql.Data.MySqlClient;
using capaEntidad;
using System.Windows.Forms;
using System.Data;


namespace capaDatos
{
    public class CDCliente
    {
        //cadena de conexion a la base de datos MySql
        string CadenaConexion = "Server=localhost;User=root;Password=2005;Port=3306;database=curso_cs";

        public void PruebaConexion()
        {
            
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);

           try
            {
                mySqlConnection.Open();
            }
           catch(Exception ex)
          {

                MessageBox.Show("ERROR AL CONECTARSE" + ex.Message);
                return;
          }
            mySqlConnection.Close();
            MessageBox.Show("CONECTADO!");
            
        }
        //metodo para insertar un nuevo cliente 
        public void Crear(CECliente cE)
         {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "INSERT INTO `clientes` (`nombre`, `apellido`, `foto`) VALUES ('"+ cE.Nombre + "', '"+ cE.Apellido + "', '"+ MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) +"');";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("REGISTRO CREADO!");

        }
        //metodo para editar cliente
        public void Editar(CECliente cE)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "UPDATE `clientes` SET `nombre`='"+ cE.Nombre + "', `apellido`='"+ cE.Apellido + "', `foto`='"+ MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) +"' WHERE  `id`=" + cE.Id + ";";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("REGISTRO ACTUALIZADO!");

        }

        //metodo para eliminar cliente
        public void Eliminar(CECliente cE)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open();
            string Query = "DELETE FROM `clientes` WHERE  `id`=" + cE.Id + ";";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
            mySqlCommand.ExecuteNonQuery();
            mySqlConnection.Close();
            MessageBox.Show("REGISTRO ELIMINADO!");

        }

        //metodo para listar cliente 
        public DataSet Listar()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(CadenaConexion);
            mySqlConnection.Open(); // abre la conexion 
            string Query = "SELECT * FROM `clientes` LIMIT 1000;"; //consulta para obtener datos
            MySqlDataAdapter Adaptador;
            DataSet dataSet = new DataSet();

            //adaptador para llenar el DataTable con los resultados
            Adaptador = new MySqlDataAdapter(Query, mySqlConnection);
            Adaptador.Fill(dataSet, "tbl"); //llena el DataTable con los datos

            return dataSet;// devuelve la tabla con los clientes

        }
    }
}
// lo que se logra apreciar es la realizacion del comando que se realizo en Heidi con la finalidad de hacer un registro
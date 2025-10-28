using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tarea_3_Unidad_4.Pojo;

namespace Tarea_3_Unidad_4.Backend
{
    public class clsDaoProductos
    {
        /// <summary>
        /// Recupera un producto en base a su código de barras
        /// </summary>
        /// <param name="codigoBarra">Código de barras del producto</param>
        /// <returns></returns>
        /// <exception cref="Exception">No se encontró el producto u ocurrió otro error durante la recuperación</exception>
        public clsProducto obtenerProducto(string codigoBarra)
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = "server=localhost;database=sistema_venta;uid=root;pwd=whythough.210";
            cn.Open();

            string query = "SELECT codigo_barra,nombre,fecha_cad,descripcion,precio,categoria,existencia,descontinuado " +
                "from productos where codigo_barra=@codigo_barra;";
            MySqlCommand cmd = new MySqlCommand(query, cn);
            try
            {
                cmd.Parameters.AddWithValue("codigo_barra", codigoBarra);
                MySqlDataReader reader = cmd.ExecuteReader();

                reader.Read();
                clsProducto producto = new clsProducto();

                producto.codigoBar = reader.GetString(0);
                producto.nombre = reader.GetString(1);
                producto.fecha_cad = reader.GetDateTime(2);
                producto.descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3);
                producto.precio = reader.GetDecimal(4);
                producto.categoria = reader.GetString(5);
                producto.existencia = reader.GetInt32(6);
                producto.descontinuado = reader.GetBoolean(7);
                return producto;
            }
            catch (Exception ex)
            {
                throw new Exception("No existe ningún producto asociado con el código de barras");
            }
            finally
            {
                cmd.Dispose();
                cn.Close();
                cn.Dispose();
            }
        }

        /// <summary>
        /// Descontinua una lista de productos
        /// </summary>
        /// <param name="productos">Lista de productos escaneados por el usuario</param>
        /// <returns>True si se completó la acción, false de lo contrario</returns>
        /// <exception cref="Exception">No se completó la transacción correctamente</exception>
        public bool discontinuar(List<clsProducto> productos)
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = "server=localhost;database=sistema_venta;uid=root;pwd=whythough.210";
            cn.Open();

            MySqlTransaction trans = cn.BeginTransaction();
            try
            {
                foreach (clsProducto producto in productos)
                {
                    string query = "UPDATE productos SET descontinuado = TRUE WHERE codigo_barra = @codigo_barra;";
                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("codigo_barra", producto.codigoBar);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                }
                trans.Commit();
                return true;

            }
            catch (Exception ex)
            {
                trans.Rollback(); 
                throw new Exception("No se pudo finalizar la operación");
            }
            finally
            {
                cn.Close();
                cn.Dispose();
            }
        }

        /// <summary>
        /// Obtiene los datos de los productos registrados en la base de datos
        /// </summary>
        /// <returns>Lista con los productos</returns>
        /// <exception cref="Exception">Ocurrió en error al acceder a la base de datos</exception>
        public List<clsProducto> obtenerProductos()
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = "server=localhost;database=sistema_venta;uid=root;pwd=whythough.210";
            cn.Open();
            string query = "SELECT codigo_barra,nombre,fecha_cad,descripcion,precio,categoria,existencia,descontinuado " +
                "from productos;";
            MySqlCommand cmd = new MySqlCommand(query, cn);
            try
            {
                MySqlDataReader reader = cmd.ExecuteReader();
                List<clsProducto> productos = new List<clsProducto>();
                while (reader.Read())
                {
                    clsProducto producto = new clsProducto();
                    producto.codigoBar = reader.GetString(0);
                    producto.nombre = reader.GetString(1);
                    producto.fecha_cad = reader.GetDateTime(2);
                    producto.descripcion = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    producto.precio = reader.GetDecimal(4);
                    producto.categoria = reader.GetString(5);
                    producto.existencia = reader.GetInt32(6);
                    producto.descontinuado = reader.GetBoolean(7);
                    productos.Add(producto);
                }
                return productos;
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al cargar los productos");
            }
            finally
            {
                cmd.Dispose();
                cn.Close();
                cn.Dispose();
            }

        }

        /// <summary>
        /// Registra un producto en la base de datos
        /// </summary>
        /// <param name="producto">Producto a registrar</param>
        /// <returns>True si se registró correctamente, False en caso contrario</returns>
        /// <exception cref="Exception">Ocurrió un error al registrar el producto</exception>
        public bool registrarProducto(clsProducto producto)
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = "server=localhost;database=sistema_venta;uid=root;pwd=whythough.210";
            cn.Open();
            string query = "insert into productos (codigo_barra, nombre, descripcion, " +
                "precio, existencia, fecha_cad,categoria) values (@codigo_barra, @nombre, @descripcion, " +
                "@precio, @existencia, @fecha_cad,@categoria);";
            MySqlCommand cmd = new MySqlCommand(query, cn);

            try
            {
                cmd = new MySqlCommand(query, cn);
                cmd.Parameters.AddWithValue("codigo_barra", producto.codigoBar);
                cmd.Parameters.AddWithValue("nombre", producto.nombre);
                cmd.Parameters.AddWithValue("descripcion", producto.descripcion);
                cmd.Parameters.AddWithValue("precio", producto.precio);
                cmd.Parameters.AddWithValue("existencia", producto.existencia);
                cmd.Parameters.AddWithValue("fecha_cad", producto.fecha_cad);
                cmd.Parameters.AddWithValue("categoria", producto.categoria);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    throw new Exception("No se puede insertar el producto porque ya existe");
                }
                return false;
            }
            finally
            {
                cmd.Dispose();
                cn.Close();
                cn.Dispose();
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Transacciones_de_productos
{
    internal class ProductoDAL
    {
        private string cadenaConexion = "Server=localhost;Database=inventario;Uid=root;Pwd=root;";

        public Producto ObtenerProductoPorCodigo(string codigo)
        {
            Producto prod = null;

            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                conn.Open();
                string query = "SELECT * FROM productos WHERE codigo_barras = @codigo LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigo);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            prod = new Producto
                            {
                                CodigoBarras = reader["codigo_barras"].ToString(),
                                Nombre = reader["nombre"].ToString(),
                                Descripcion = reader["descripcion"].ToString(),
                                PrecioCompra = Convert.ToDecimal(reader["precio_compra"]),
                                PrecioVenta = Convert.ToDecimal(reader["precio_venta"]),
                                Stock = Convert.ToInt32(reader["stock"]),
                                Descontinuado = Convert.ToBoolean(reader["descontinuado"])
                            };
                        }
                    }
                }
            }
            return prod;
        }

        /// <summary>
        /// Marca un producto como descontinuado utilizando una transacción.
        /// </summary>
        /// <param name="codigo">El código del producto a descontinuar.</param>
        /// <returns>True si la operación fue exitosa, False en caso contrario.</returns>
        public bool DescontinuarProducto(string codigo)
        {
            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                conn.Open();

                MySqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    // 2. CREAR EL COMANDO VINCULADO A LA TRANSACCIÓN
                    string query = "UPDATE productos SET descontinuado = TRUE WHERE codigo_barras = @codigo";
                    MySqlCommand cmd = new MySqlCommand(query, conn, transaccion);
                    cmd.Parameters.AddWithValue("@codigo", codigo);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        transaccion.Commit();
                        return true;
                    }
                    else
                    {
                        // Si no se encontró el producto, revertir aunque no haya daño
                        transaccion.Rollback();
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaccion.Rollback();
                    }
                    catch { /* ignorar errores en rollback */ }

                    throw new Exception("Error en la transacción: " + ex.Message, ex);
                }
            }
        }
    }
}

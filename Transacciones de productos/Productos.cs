using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Transacciones_de_productos
{
    public partial class Productos : Form
    {
        private readonly ProductoDAL productoDAL;

        public Productos()
        {
            InitializeComponent();
            productoDAL = new ProductoDAL();

            ConfigurarGrid();

            txtClave.ReadOnly = false;
            txtClave.Enabled = true;
            txtClave.ShortcutsEnabled = true;

            var ctx = new ContextMenu();
            ctx.MenuItems.Add(new MenuItem("Pegar", (s, e) =>
            {
                if (Clipboard.ContainsText())
                    ProcesarTextoPegado(Clipboard.GetText(TextDataFormat.Text));
            }));
            ctx.MenuItems.Add(new MenuItem("Limpiar", (s, e) => txtClave.Clear()));
            txtClave.ContextMenu = ctx;

            this.Shown += (s, e) => txtClave.Focus();
        }

        private void ConfigurarGrid()
        {
            dataGridViewProductos.Columns.Clear();

            dataGridViewProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProductos.MultiSelect = false;
            dataGridViewProductos.AllowUserToAddRows = false;
            dataGridViewProductos.ReadOnly = false;

            dataGridViewProductos.Columns.Add("Codigo", "Código");
            dataGridViewProductos.Columns.Add("Nombre", "Nombre");
            dataGridViewProductos.Columns.Add("Precio", "Precio Venta");
            dataGridViewProductos.Columns.Add("Stock", "Stock");
            dataGridViewProductos.Columns.Add("Estado", "Estado");

            dataGridViewProductos.Columns["Precio"].DefaultCellStyle.Format = "N2";
            dataGridViewProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void dataGridViewProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            DataGridViewRow filaSeleccionada = null;

            if (dataGridViewProductos.SelectedRows != null && dataGridViewProductos.SelectedRows.Count > 0)
            {
                filaSeleccionada = dataGridViewProductos.SelectedRows[0];
            }
            else if (dataGridViewProductos.CurrentRow != null)
            {
                filaSeleccionada = dataGridViewProductos.CurrentRow;
            }

            if (filaSeleccionada == null)
            {
                MessageBox.Show("Por favor, selecciona un producto de la tabla.");
                return;
            }

            var codigoObj = filaSeleccionada.Cells["Codigo"].Value;
            if (codigoObj == null)
            {
                MessageBox.Show("La fila seleccionada no contiene un código válido.");
                return;
            }

            string codigo = codigoObj.ToString();
            string estadoActual = (filaSeleccionada.Cells["Estado"].Value ?? string.Empty).ToString();

            if (string.Equals(estadoActual, "DESCONTINUADO", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El producto ya está descontinuado.");
                return;
            }

            if (MessageBox.Show("¿Seguro que deseas descontinuar este producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bool exito = productoDAL.DescontinuarProducto(codigo);

                    if (exito)
                    {
                        MessageBox.Show("Producto descontinuado correctamente.");
                        filaSeleccionada.Cells["Estado"].Value = "DESCONTINUADO";
                        filaSeleccionada.DefaultCellStyle.BackColor = Color.LightGray;
                    }
                    else
                    {
                        MessageBox.Show("No se pudo descontinuar el producto.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al descontinuar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtClave_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.V) || (e.Shift && e.KeyCode == Keys.Insert))
            {
                if (Clipboard.ContainsText())
                {
                    ProcesarTextoPegado(Clipboard.GetText(TextDataFormat.Text));
                    e.SuppressKeyPress = true;
                    return;
                }
            }

            if (e.KeyCode == Keys.Enter)
            {
                string codigo = txtClave.Text.Trim();
                if (!string.IsNullOrEmpty(codigo))
                {
                    BuscarYAgregarProducto(codigo);
                    txtClave.Clear();
                }
                e.SuppressKeyPress = true;
            }
        }

        private void txtClave_TextChanged(object sender, EventArgs e)
        {
            if (txtClave.Text.Contains("\n") || txtClave.Text.Contains("\r"))
            {
                string codigoLimpio = txtClave.Text.Replace("\r", "").Replace("\n", "").Trim();
                if (!string.IsNullOrEmpty(codigoLimpio))
                {
                    BuscarYAgregarProducto(codigoLimpio);
                }
                txtClave.Clear();
            }
        }

        /// <summary>
        /// Normaliza el texto pegado y ejecuta la búsqueda (toma la primera token si hay espacios).
        /// </summary>
        private void ProcesarTextoPegado(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return;

            var limpio = texto.Replace("\r", " ").Replace("\n", " ").Trim();
            var primer = limpio.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

            if (!string.IsNullOrEmpty(primer))
            {
                BuscarYAgregarProducto(primer);
                txtClave.Clear();
            }
        }

        private void BuscarYAgregarProducto(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    return;

                Producto prod = productoDAL.ObtenerProductoPorCodigo(codigo);

                if (prod != null)
                {
                    foreach (DataGridViewRow row in dataGridViewProductos.Rows)
                    {
                        if (row.IsNewRow) continue;

                        var existingCodigo = row.Cells["Codigo"].Value?.ToString();
                        if (string.Equals(existingCodigo, prod.CodigoBarras, StringComparison.OrdinalIgnoreCase))
                        {
                            row.Cells["Nombre"].Value = prod.Nombre;
                            row.Cells["Precio"].Value = prod.PrecioVenta;
                            row.Cells["Stock"].Value = prod.Stock;
                            row.Cells["Estado"].Value = prod.Descontinuado ? "DESCONTINUADO" : "Activo";
                            row.DefaultCellStyle.BackColor = prod.Descontinuado ? Color.LightGray : Color.White;
                            txtClave.Focus();
                            return;
                        }
                    }

                    string estado = prod.Descontinuado ? "DESCONTINUADO" : "Activo";

                    dataGridViewProductos.Rows.Add(
                        prod.CodigoBarras,
                        prod.Nombre,
                        prod.PrecioVenta,
                        prod.Stock,
                        estado
                    );

                    txtClave.Focus();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado en la base de datos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtClave.Focus();
            }
        }
    }
}

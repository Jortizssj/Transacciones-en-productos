using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transacciones_de_productos
{
    internal class Producto
    {
        public string CodigoBarras { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public int IdCategoria { get; set; }
        public string Proveedor { get; set; }
        public bool Descontinuado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}

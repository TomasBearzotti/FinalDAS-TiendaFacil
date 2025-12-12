using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("DetalleFacturas")]
    public class DetalleFactura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int FacturaId { get; set; }
        public Factura Factura { get; set; } // Relación con factura

        public int ProductoId { get; set; }
        public Producto Producto { get; set; } // Relación con producto

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        // Subtotal del detalle (cantidad * precio unitario)
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}

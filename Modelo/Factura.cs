using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("Facturas")]
    public class Factura
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Numero { get; set; }
        public DateTime Fecha { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } // Relación con cliente

        private const decimal IVA_PorcentajeDefault = 0.21m; // Valor predeterminado del IVA
        public static decimal IVA_Porcentaje { get; set; } = IVA_PorcentajeDefault;

        public List<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>(); // Relación con detalles de factura

        // Propiedad para calcular el subtotal
        public decimal Subtotal => Detalles.Sum(d => d.Subtotal);

        // Propiedad para calcular el IVA (según el porcentaje actual)
        public decimal IVA => Subtotal * IVA_Porcentaje;

        // Propiedad para calcular el total final
        public decimal Total => Subtotal + IVA;
    }
}

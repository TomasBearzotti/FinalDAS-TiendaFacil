using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("Clientes")]
    public class Cliente : Persona
    {
        public string? DNI { get; set; }
        public string? CUIT { get; set; }

        public List<Factura> Facturas { get; set; } = new List<Factura>(); // Relación con facturas
    }
}

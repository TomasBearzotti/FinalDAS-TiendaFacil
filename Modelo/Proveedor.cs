using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("Proveedores")]
    public class Proveedor : Persona
    {
        public string CUIT { get; set; }

        public List<Producto> Productos { get; set; } = new List<Producto>(); // Relación con productos
    }
}

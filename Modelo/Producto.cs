using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Codigo { get; set; }  
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        // Relación con Categoria (uno a muchos)
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        // Relación con Proveedor (uno a muchos)
        public int? ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; }
    }
}

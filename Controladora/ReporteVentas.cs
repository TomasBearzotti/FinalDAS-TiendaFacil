using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ReporteVentas
    {
        private static ReporteVentas instancia;

        public static ReporteVentas Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ReporteVentas();
                }
                return instancia;
            }
        }

        private Context contextTiendaMinorista;

        public ReporteVentas()
        {
            contextTiendaMinorista = new Context();
        }

        public List<(string Nombre, string DNI, string CUIT, string Contacto, int ProductosComprados)> ListarClientesConVentas(DateTime desde, DateTime hasta)
        {
            var clientesConVentas = contextTiendaMinorista.Facturas
                .Where(f => f.Fecha >= desde && f.Fecha <= hasta)
                .GroupBy(f => f.Cliente)
                .Select(grupo => new
                {
                    Nombre = grupo.Key.Nombre,
                    DNI = grupo.Key.DNI,
                    CUIT = grupo.Key.CUIT,
                    Contacto = grupo.Key.Contacto,
                    ProductosComprados = grupo.Sum(f => f.Detalles.Sum(d => d.Cantidad))
                })
                .ToList();

            return clientesConVentas.Select(c => (
                c.Nombre,
                c.DNI,
                c.CUIT,
                c.Contacto,
                c.ProductosComprados
            )).ToList();
        }

        public List<(string Nombre, string Descripcion, int CantidadVendida)> ListarProductosMasVendidos(DateTime desde, DateTime hasta)
        {
            var productosVendidos = contextTiendaMinorista.DetalleFacturas
                .Include(d => d.Producto)
                .Where(d => d.Factura.Fecha >= desde && d.Factura.Fecha <= hasta)
                .GroupBy(d => d.Producto)
                .Select(g => new
                {
                    Producto = g.Key,
                    CantidadVendida = g.Sum(d => d.Cantidad)
                })
                .OrderByDescending(p => p.CantidadVendida) 
                .ToList();

            // Convertir a una lista de tuplas
            return productosVendidos.Select(p => (
                p.Producto.Nombre,
                p.Producto.Descripcion,
                p.CantidadVendida
            )).ToList();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controladora
{
    public class GestionVentas
    {
        private static GestionVentas instancia;

        public static GestionVentas Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new GestionVentas();
                }
                return instancia;
            }
        }

        private Context contextTiendaMinorista;

        public GestionVentas()
        {
            contextTiendaMinorista = new Context();
        }

        public List<Factura> ListarFacturas()
        {
            return contextTiendaMinorista.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalles)
                .ThenInclude(d => d.Producto)
                .OrderBy(f => f.Fecha)
                .ToList();
        }

        // Método para generar la factura
        public string RegistrarVenta(int clienteId, List<(int productoId, int cantidad)> productosSeleccionados)
        {
            using var transaction = contextTiendaMinorista.Database.BeginTransaction();
            try
            {
                var cliente = contextTiendaMinorista.Clientes.Find(clienteId);
                if (cliente == null)
                {
                    return "Error: Cliente no encontrado.";
                }

                var factura = new Factura
                {
                    ClienteId = clienteId,
                    Fecha = DateTime.Now
                };

                decimal subtotal = 0;

                foreach (var (productoId, cantidad) in productosSeleccionados)
                {
                    var producto = contextTiendaMinorista.Productos.Find(productoId);
                    if (producto == null)
                    {
                        return $"Error: Producto con ID {productoId} no encontrado.";
                    }

                    if (producto.Stock < cantidad)
                    {
                        return $"Error: Stock insuficiente para el producto {producto.Nombre}. Disponible: {producto.Stock}";
                    }

                    var detalle = new DetalleFactura
                    {
                        ProductoId = productoId,
                        Cantidad = cantidad,
                        PrecioUnitario = producto.Precio
                    };

                    factura.Detalles.Add(detalle);
                    producto.Stock -= cantidad;
                    subtotal += detalle.Subtotal;
                }

                decimal iva = subtotal * Factura.IVA_Porcentaje;
                decimal total = subtotal + iva;

                contextTiendaMinorista.Facturas.Add(factura);
                contextTiendaMinorista.SaveChanges();

                transaction.Commit();
                return $"Venta registrada exitosamente. Subtotal: {subtotal}, IVA: {iva}, Total: {total}";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return $"Ocurrió un error al registrar la venta: {ex.Message}";
            }
        }

        // Método para modificar un producto en la factura
        public string ModificarProductoFactura(int productoId, int nuevaCantidad, int cantidadExistente)
        {
            var detalleFactura = contextTiendaMinorista.DetalleFacturas
                .FirstOrDefault(d => d.ProductoId == productoId);

            if (detalleFactura != null)
            {
                detalleFactura.Cantidad = cantidadExistente + nuevaCantidad;
                contextTiendaMinorista.SaveChanges();

                return "Producto modificado exitosamente.";
            }
            else
            {
                return "El producto no existe en la factura.";
            }
        }

        // Método para eliminar un producto de la factura
        public string EliminarProductoFactura(int productoId)
        {
            var detalleFactura = contextTiendaMinorista.DetalleFacturas
                .FirstOrDefault(d => d.ProductoId == productoId);

            if (detalleFactura != null)
            {
                contextTiendaMinorista.DetalleFacturas.Remove(detalleFactura);
                contextTiendaMinorista.SaveChanges();

                return "Producto eliminado exitosamente.";
            }
            else
            {
                return "El producto no existe en la factura.";
            }
        }

        // Eliminar una factura
        public string EliminarFactura(int numeroFactura)
        {
            try
            {
                var factura = contextTiendaMinorista.Facturas
                    .Include(f => f.Detalles)
                    .FirstOrDefault(f => f.Numero == numeroFactura);

                if (factura == null)
                {
                    return "Error: Factura no encontrada.";
                }

                foreach (var detalle in factura.Detalles)
                {
                    contextTiendaMinorista.DetalleFacturas.Remove(detalle);
                }

                contextTiendaMinorista.Facturas.Remove(factura);
                contextTiendaMinorista.SaveChanges();
                return "Factura eliminada exitosamente.";
            }
            catch
            {
                return "Ocurrió un error al eliminar la factura.";
            }
        }

    }
}
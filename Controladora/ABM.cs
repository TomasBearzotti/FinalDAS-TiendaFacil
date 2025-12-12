using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ABM
    {
        private static ABM instancia;

        public static ABM Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ABM();
                }
                return instancia;
            }
        }

        private Context contextTiendaMinorista;

        public ABM()
        {
            contextTiendaMinorista = new Context();
        }

        public ReadOnlyCollection<Cliente> ListarClientes()
        {
            return contextTiendaMinorista.Clientes.ToList().AsReadOnly();
        }
        #region Cliente
        // Agregar un cliente
        public string AgregarCliente(Cliente nuevoCliente)
        {
            try
            {
                // Verificar si ya existe un cliente con el mismo DNI o CUIT
                bool clienteExistente = contextTiendaMinorista.Clientes.Any(c =>
                    (!string.IsNullOrEmpty(nuevoCliente.DNI) && c.DNI == nuevoCliente.DNI) || // Verificar coincidencia de DNI si no es null
                    (!string.IsNullOrEmpty(nuevoCliente.CUIT) && c.CUIT == nuevoCliente.CUIT)); // Verificar coincidencia de CUIT si no es null

                if (clienteExistente)
                {
                    return "Error: Ya existe un cliente con el mismo DNI o CUIT.";
                }

                // Agregar el nuevo cliente a la base de datos
                contextTiendaMinorista.Clientes.Add(nuevoCliente);
                contextTiendaMinorista.SaveChanges();
                return "Cliente agregado exitosamente.";
            }
            catch (Exception ex)
            {
                return $"Ocurrió un error en el sistema: {ex.Message}";
            }
        }

        // Modificar un cliente
        public string ModificarCliente(Cliente clienteModificado)
        {
            try
            {
                // Buscar el cliente existente en la base de datos
                var clienteExistente = contextTiendaMinorista.Clientes
                    .FirstOrDefault(c => c.Codigo == clienteModificado.Codigo);

                if (clienteExistente == null)
                {
                    return "Error: No se encontró un cliente con este código.";
                }

                // Actualizar solo los campos modificables (sin tocar Codigo)
                clienteExistente.Nombre = clienteModificado.Nombre;
                clienteExistente.DNI = clienteModificado.DNI;
                clienteExistente.CUIT = clienteModificado.CUIT;
                clienteExistente.Direccion = clienteModificado.Direccion;
                clienteExistente.Contacto = clienteModificado.Contacto;

                contextTiendaMinorista.SaveChanges();

                return "Cliente modificado exitosamente.";
            }
            catch (Exception ex)
            {
                return $"Ocurrió un error en el sistema: {ex.Message}";
            }
        }

        // Eliminar un cliente
        public string EliminarCliente(int codigoCliente)
        {
            try
            {
                // Buscar el cliente a eliminar
                var clienteAEliminar = contextTiendaMinorista.Clientes
                    .FirstOrDefault(c => c.Codigo == codigoCliente);

                if (clienteAEliminar == null)
                {
                    return "Error: No se encontró el cliente a eliminar.";
                }

                // Eliminar el cliente
                contextTiendaMinorista.Clientes.Remove(clienteAEliminar);
                contextTiendaMinorista.SaveChanges();

                return "Cliente eliminado correctamente.";
            }
            catch (Exception ex)
            {
                return $"Ocurrió un error en el sistema: {ex.Message}";
            }
        }
        #endregion

        public ReadOnlyCollection<Proveedor> ListarProveedores()
        {
            return contextTiendaMinorista.Proveedores.ToList().AsReadOnly();
        }
        #region Proveedor
        // Agregar un proveedor
        public string AgregarProveedor(Proveedor nuevoProveedor)
        {
            try
            {
                // Verificar si ya existe un proveedor con el mismo CUIT
                if (contextTiendaMinorista.Proveedores.Any(p => p.CUIT == nuevoProveedor.CUIT))
                {
                    return "Error: Ya existe un proveedor con este CUIT.";
                }

                contextTiendaMinorista.Proveedores.Add(nuevoProveedor);
                contextTiendaMinorista.SaveChanges();
                return "Proveedor agregado exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Modificar un proveedor
        public string ModificarProveedor(Proveedor proveedorModificado)
        {
            try
            {
                var proveedorExistente = contextTiendaMinorista.Proveedores
                    .FirstOrDefault(p => p.Codigo == proveedorModificado.Codigo);

                if (proveedorExistente == null)
                {
                    return "Error: No se encontró un proveedor con este código.";
                }

                // Actualizar solo los campos que han sido modificados
                proveedorExistente.Nombre = proveedorModificado.Nombre;
                proveedorExistente.CUIT = proveedorModificado.CUIT;
                proveedorExistente.Direccion = proveedorModificado.Direccion;
                proveedorExistente.Contacto = proveedorModificado.Contacto;

                contextTiendaMinorista.SaveChanges();
                return "Proveedor modificado exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Eliminar un proveedor
        public string EliminarProveedor(int codigo)
        {
            try
            {
                var proveedorExistente = contextTiendaMinorista.Proveedores
                    .FirstOrDefault(p => p.Codigo == codigo);

                if (proveedorExistente == null)
                {
                    return "Error: No se encontró un proveedor con este código.";
                }

                contextTiendaMinorista.Proveedores.Remove(proveedorExistente);
                contextTiendaMinorista.SaveChanges();
                return "Proveedor eliminado exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }
        #endregion

        public ReadOnlyCollection<Categoria> ListarCategorias()
        {
            return contextTiendaMinorista.Categorias.ToList().AsReadOnly();
        }
        #region Categoria
        // Agregar una categoría
        public string AgregarCategoria(Categoria nuevaCategoria)
        {
            try
            {
                if (contextTiendaMinorista.Categorias.Any(c => c.Codigo == nuevaCategoria.Codigo))
                {
                    return "Error: Ya existe una categoría con este código.";
                }

                contextTiendaMinorista.Categorias.Add(nuevaCategoria);
                contextTiendaMinorista.SaveChanges();
                return "Categoría agregada exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Modificar una categoría
        public string ModificarCategoria(Categoria categoriaModificada)
        {
            try
            {
                var categoriaExistente = contextTiendaMinorista.Categorias
                    .FirstOrDefault(c => c.Codigo == categoriaModificada.Codigo);

                if (categoriaExistente == null)
                {
                    return "Error: No se encontró una categoría con este código.";
                }

                categoriaExistente.Nombre = categoriaModificada.Nombre;
                categoriaExistente.Descripcion = categoriaModificada.Descripcion;

                contextTiendaMinorista.SaveChanges();
                return "Categoría modificada exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Eliminar una categoría
        public string EliminarCategoria(int codigo)
        {
            try
            {
                var categoriaExistente = contextTiendaMinorista.Categorias
                    .FirstOrDefault(c => c.Codigo == codigo);

                if (categoriaExistente == null)
                {
                    return "Error: No se encontró una categoría con este código.";
                }

                contextTiendaMinorista.Categorias.Remove(categoriaExistente);
                contextTiendaMinorista.SaveChanges();
                return "Categoría eliminada exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }
        #endregion

        public ReadOnlyCollection<Producto> ListarProductos()
        {
            return contextTiendaMinorista.Productos.Include(p => p.Categoria).Include(p => p.Proveedor).ToList().AsReadOnly();
        }
        #region Producto
        public string AgregarProducto(Producto nuevoProducto, int categoriaId, int proveedorId)
        {
            try
            {
                if (contextTiendaMinorista.Productos.Any(p => p.Codigo == nuevoProducto.Codigo))
                {
                    return "Error: Ya existe un producto con este código.";
                }

                // Asignar categoría y proveedor
                var categoria = contextTiendaMinorista.Categorias.Find(categoriaId);
                var proveedor = contextTiendaMinorista.Proveedores.Find(proveedorId);

                if (categoria == null || proveedor == null)
                {
                    return "Error: Categoría o Proveedor no encontrados.";
                }

                nuevoProducto.Categoria = categoria;
                nuevoProducto.Proveedor = proveedor;
                nuevoProducto.Stock = 0; // Inicializar el stock en 0

                contextTiendaMinorista.Productos.Add(nuevoProducto);
                contextTiendaMinorista.SaveChanges();
                return "Producto agregado exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Modificar un producto (sin modificar stock)
        public string ModificarProducto(Producto productoModificado, int categoriaId, int proveedorId)
        {
            try
            {
                var productoExistente = contextTiendaMinorista.Productos
                    .FirstOrDefault(p => p.Codigo == productoModificado.Codigo);

                if (productoExistente == null)
                {
                    return "Error: No se encontró un producto con este código.";
                }

                // Actualizar datos del producto (excepto el stock)
                productoExistente.Nombre = productoModificado.Nombre;
                productoExistente.Descripcion = productoModificado.Descripcion;
                productoExistente.Precio = productoModificado.Precio;

                // Actualizar categoría y proveedor
                var categoria = contextTiendaMinorista.Categorias.Find(categoriaId);
                var proveedor = contextTiendaMinorista.Proveedores.Find(proveedorId);

                if (categoria == null || proveedor == null)
                {
                    return "Error: Categoría o Proveedor no encontrados.";
                }

                productoExistente.Categoria = categoria;
                productoExistente.Proveedor = proveedor;

                contextTiendaMinorista.SaveChanges();
                return "Producto modificado exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Eliminar un producto
        public string EliminarProducto(int codigo)
        {
            try
            {
                var productoExistente = contextTiendaMinorista.Productos
                    .FirstOrDefault(p => p.Codigo == codigo);

                if (productoExistente == null)
                {
                    return "Error: No se encontró un producto con este código.";
                }

                contextTiendaMinorista.Productos.Remove(productoExistente);
                contextTiendaMinorista.SaveChanges();
                return "Producto eliminado exitosamente.";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }

        // Controlar y actualizar el stock de un producto
        public string ActualizarStock(int codigoProducto, int cantidad)
        {
            try
            {
                var producto = contextTiendaMinorista.Productos
                    .FirstOrDefault(p => p.Codigo == codigoProducto);

                if (producto == null)
                {
                    return "Error: Producto no encontrado.";
                }

                producto.Stock += cantidad; // Actualizar el stock
                contextTiendaMinorista.SaveChanges();

                return $"Stock actualizado. Nuevo stock: {producto.Stock}";
            }
            catch
            {
                return "Ocurrió un error en el sistema.";
            }
        }
#endregion
    }
}

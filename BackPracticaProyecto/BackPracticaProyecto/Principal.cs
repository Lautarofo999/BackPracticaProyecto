using CEntidades;
using CDatos.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackPracticaProyecto
{
    public class Principal
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public List<Cliente> DevolverListaClientes()
        {
            return context.Clientes.ToList();
        }
        public List<CelularNuevo> DevolverListaCelusNuevos()
        {
            return context.CelusNuevos.ToList();
        }
        public List<Pedido> DevolverListaPedidos()
        {
            return context.Pedidos.ToList();
        }
        public List<CelularUsado> DevolverListaCelusUsados()
        {
            return context.CelusUsados.ToList();
        }
        public List<Notebook> DevolverListaNotebooks()
        {
            return context.Notebooks.ToList();
        }
        public List<Producto> DevolverListaProductos()
        {
            return context.Productos.ToList();
        }
        public List<CelularNuevo> DevolverCNCatalogo()
        {
            List<CelularNuevo> lista = new List<CelularNuevo>();

            if (lista == null)
            {
                throw new Exception("DS");
            }

            foreach (CelularNuevo cn in context.CelusNuevos)
            {
                if (cn.Disponibilidad == Producto.DispStock.Disponible)
                {
                    lista.Add(cn);
                }
            }
            return lista;
        }
        public List<CelularUsado> DevolverCUCatalogo()
        {
            List<CelularUsado> lista = new List<CelularUsado>();

            if (lista == null)
            {
                throw new Exception("DS");
            }

            foreach (CelularUsado cu in context.CelusUsados)
            {
                if (cu.Disponibilidad == Producto.DispStock.Disponible)
                {
                    lista.Add(cu);
                }
            }
            return lista;
        }
        public List<Notebook> DevolverNoteCatalogo()
        {
            List<Notebook> lista = new List<Notebook>();

            if (lista == null)
            {
                throw new Exception("Error");
            }

            foreach (Notebook n in context.Notebooks)
            {
                if (n.Disponibilidad == Producto.DispStock.Disponible)
                {
                    lista.Add(n);
                }
            }
            return lista;
        }
        public void AltaCliente(Cliente cliente)
        {
            if (cliente == null)
            {
                throw new NullReferenceException();
            }

            context.Clientes.Add(cliente);
            context.SaveChanges();
        }
        public void BajaCliente(Cliente cliente)
        {
            var clienteBuscado = context.Clientes.Find(cliente.IdCliente);
            if (clienteBuscado == null)
            {
                throw new NullReferenceException("No se encontro el cliente");
            }

            context.Clientes.Remove(cliente);
            context.SaveChanges();
        }
        public void ModificacionCliente(Cliente clienteMod)
        {
            var clienteBuscado = context.Clientes.Find(clienteMod.IdCliente);
            if (clienteBuscado == null)
            {
                throw new NullReferenceException("No se encontro el cliente buscado");
            }

            clienteBuscado.Nombre = clienteMod.Nombre;
            clienteBuscado.Contrasenia = clienteMod.Contrasenia;
            clienteBuscado.Apellido = clienteMod.Apellido;
            clienteBuscado.Usuario = clienteMod.Usuario;
            context.SaveChanges();
        }
        public void AltaPedido(Pedido pedido)
        {
            if (pedido == null)
            {
                throw new NullReferenceException("No se pudo dar de alta el pedido");
            }

            context.Pedidos.Add(pedido);
            context.SaveChanges();
        }
        public void AgregarProducto(List<Producto> lista, Producto producto)
        {
            if (producto.Disponibilidad == Producto.DispStock.Disponible)
            {
                producto.Stock -= 1;
                if (producto.Stock == 0)
                {
                    producto.Disponibilidad = Producto.DispStock.NoDisponible;
                }
                lista.Add(producto);
                context.SaveChanges();
            }
            else
            {
                throw new Exception("El producto no esta disponible");
            }
        }
        public void DevolucionProductos(List<Producto> lista)
        {
            if (lista == null)
            {
                throw new NullReferenceException("Lista incompleta");
            }

            foreach (Producto p in lista)
            {
                p.Stock += 1;
                if (p.Disponibilidad == Producto.DispStock.NoDisponible)
                {
                    p.Disponibilidad = Producto.DispStock.Disponible;
                }
                context.SaveChanges();
            }
        }
        public void AltaCeluNuevo(CelularNuevo celu)
        {
            if (celu == null)
            {
                throw new NullReferenceException("No se pudo dar de alta el celular");
            }

            context.CelusNuevos.Add(celu);
            context.SaveChanges();
        }
        public void BajaCeluNuevo(CelularNuevo celu)
        {
            var celuBuscado = context.CelusNuevos.Find(celu.Id);
            if (celuBuscado == null)
            {
                throw new NullReferenceException("No se encontro el celular buscado");
            }

            context.CelusNuevos.Remove(celu);
            context.SaveChanges();
        }
        public void ModificacionCeluNuevo(CelularNuevo celuMod)
        {
            var celuBuscado = context.CelusNuevos.Find(celuMod.Id);
            if (celuBuscado == null)
            {
                throw new NullReferenceException("No se encontro el celular buscado");
            }

            celuBuscado.MarcaProducto = celuMod.MarcaProducto;
            celuBuscado.NombreProducto = celuMod.NombreProducto;
            celuBuscado.Precio = celuMod.Precio;
            celuBuscado.Almacenamiento = celuMod.Almacenamiento;
            celuBuscado.Garantia = celuMod.Garantia;
            context.SaveChanges();
        }
        public void AltaCeluUsado(CelularUsado celu)
        {
            if (celu == null)
            {
                throw new NullReferenceException("No se pudo dar de alta el celular");
            }
            context.CelusUsados.Add(celu);
            context.SaveChanges();
        }
        public void BajaCeluUsado(CelularUsado celu)
        {
            var celuBuscado = context.CelusUsados.Find(celu.Id);
            if (celuBuscado == null)
            {
                throw new NullReferenceException("No se encontro el celular buscado");
            }

            context.CelusUsados.Remove(celu);
            context.SaveChanges();
        }
        public void ModificacionCeluUsado(CelularUsado celuMod)
        {
            var celuBuscado = context.CelusUsados.Find(celuMod.Id);
            if (celuBuscado == null)
            {
                throw new NullReferenceException("No se encontro el celular buscado");
            }

            celuBuscado.MarcaProducto = celuMod.MarcaProducto;
            celuBuscado.NombreProducto = celuMod.NombreProducto;
            celuBuscado.Precio = celuMod.Precio;
            celuBuscado.Almacenamiento = celuMod.Almacenamiento;
            celuBuscado.Detalles = celuMod.Detalles;
            celuBuscado.Uso = celuMod.Uso;
            celuBuscado.CondicionBat = celuMod.CondicionBat;
            context.SaveChanges();
        }
        public void AltaNotebook(Notebook note)
        {
            if (note == null)
            {
                 throw new NullReferenceException("Error al agregar notebook");
            }

            context.Notebooks.Add(note);
            context.SaveChanges();

        }
        public void BajaNotebook(Notebook note)
        {
            var noteBuscada = context.Notebooks.Find(note.Id);
            if (noteBuscada == null)
            {
                throw new NullReferenceException("No se encontro la notebook buscada");
            }

            context.Notebooks.Remove(noteBuscada);
            context.SaveChanges();
        }
        public void ModNote(Notebook noteMod)
        {
            var noteBuscada = context.Notebooks.Find(noteMod.Id);
            if (noteBuscada == null)
            {
                throw new NullReferenceException();
            }

            noteBuscada.MarcaProducto = noteMod.MarcaProducto;
            noteBuscada.NombreProducto = noteMod.NombreProducto;  
            noteBuscada.Precio = noteMod.Precio;
            noteBuscada.Almacenamiento = noteMod.Almacenamiento;
            noteBuscada.IdiomaTeclado = noteMod.IdiomaTeclado;
            noteBuscada.CmAncho = noteMod.CmAncho;
            noteBuscada.CmAlto = noteMod.CmAlto;
            context.SaveChanges();
        }
        public void ModStock(Producto producto, int stock)
        {
            var prodBuscado = context.Productos.Find(producto.Id);
            if (prodBuscado == null)
            {
                throw new NullReferenceException("Producto no encontrado");
            }

            prodBuscado.Stock = stock;
            context.SaveChanges();
            if (prodBuscado.Disponibilidad == Producto.DispStock.Disponible)
            {
                if (stock == 0)
                {
                    prodBuscado.Disponibilidad = Producto.DispStock.NoDisponible;
                    context.SaveChanges();
                }
            }
            else
            {
                if (stock != 0)
                {
                    prodBuscado.Disponibilidad = Producto.DispStock.Disponible;
                    context.SaveChanges();
                }
            }
        }
    }
}

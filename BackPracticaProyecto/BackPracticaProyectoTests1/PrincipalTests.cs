using Microsoft.VisualStudio.TestTools.UnitTesting;
using BackPracticaProyecto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Collections;

namespace BackPracticaProyecto.Tests    
{

    [TestClass()]
    public class PrincipalTests
    {

        private List<Producto> productos;
        private Principal principal;
        private ApplicationDbContext context;

        private Cliente cliente1;
        private Cliente cliente2;
        private Cliente cliente3;
        private Cliente cliente4;

        private Notebook notebook1;
        private Notebook notebook2;
        private Notebook notebook3;
        private Notebook notebook4;

        private CelularNuevo celularNuevo1;
        private CelularNuevo celularNuevo2;

        private CelularUsado celularUsado1;
        private CelularUsado celularUsado2;

        private Productos producto1;
        private Productos producto2;
        private Productos producto3;




        [TestInitialize]
        public void Setup()
        {
            productos = new List<Producto>();
            principal = new Principal();
            context = new ApplicationDbContext();

            cliente1 = new Cliente("Lautaro", "Foss", "1234", "l.foss");
            cliente2 = new Cliente("Fabrizio", "Failla", "admin", "f.failla");
            cliente3 = new Cliente("Martin", "Saulo", "123", "m.saulo");
            cliente4 = new Cliente("Thiago", "Sterren", "321", "t.sterren");

            notebook1 = new Notebook("Lenovo", "len323", 1000000, 512, "Ingles", 22, 32.5);
            notebook2 = new Notebook("Hp", "hp543", 700000, 256, "Español", 21, 30);
            notebook3 = new Notebook("Asus", "as927", 1200000, 1024, "Ingles", 26, 35);
            notebook4 = new Notebook("Acer", "acer243", 650000, 256, "Español", 23, 34);

            celularNuevo1 = new CelularNuevo("Iphone", "10x53", 1000, 128, "Español");
            celularNuevo2 = new CelularNuevo("Samsung", "31420x53", 1000, 128, "Español");

            celularUsado1 = new CelularUsado("Motorola", "14gd53sd42", 500, 64, "Detalles...", "1 año", "Buena");
            celularUsado2 = new CelularUsado("Samsung", "1ds53", 500, 64, "Detalles...", "1 mes", "Muy buena");


            producto1 = new Producto("Hp", "Laptop232", 1000000, 500);
            producto1.stock = 100;
            producto1.disponibilidad = Producto.DispStock.Disponible;

            producto2 = new Producto("Iphone", "10x53", 1000, 128);
            producto2.stock = 20;
            producto2.disponibilidad = Producto.DispStock.Disponible;

            producto3 = new Producto("Motorola", "14gd53sd42", 600, 64);
            producto3.stock = 30;
            producto3.disponibilidad = Producto.DispStock.Disponible;

        }
        [TestMethod]
        public void AltaClienteTest()
        {
            principal.AltaCliente(cliente1);

            var clientes = principal.DevolverListaClientes();
            Assert.IsTrue(clientes.Any(c => c.nombre == "Lautaro"));
        }

        [TestMethod]
        public void BajaClienteTest()
        {
            // Arrange
            principal.AltaCliente(cliente1);
            principal.AltaCliente(cliente2);

            // Act
            principal.BajaCliente(cliente1);

            // Assert
            var clientes = principal.DevolverListaClientes();
            Assert.IsTrue(clientes.Any(c => c.nombre == "Fabrizio"));
        }

        [TestMethod]
        public void ModificacionClienteTest()
        {
            // Arrange
            principal.AltaCliente(cliente1);
            cliente1.nombre = "Lautaro Modificado";

            // Act
            principal.ModificacionCliente(cliente1);

            // Assert
            var clientes = principal.DevolverListaClientes();
            Assert.IsTrue(clientes.Any(c => c.nombre == "Lautaro Modificado"));
        }
        [TestMethod]
        public void AltaNotebookTest()
        {

            principal.AltaNotebook(notebook1);

            var notebooks = context.Notebooks.Find(notebook1.id);
            Assert.AreEqual("Lenovo", notebooks.marca_producto);

        }
        [TestMethod]
        public void BajaNotebookTest()
        {

            principal.AltaNotebook(notebook1);
            principal.AltaNotebook(notebook2);


            var notebooks = context.Notebooks.Find(notebook1.id);
            Assert.AreEqual("Lenovo", notebooks.marca_producto);

            principal.BajaNotebook(notebook1);
            var notebookB = principal.DevolverListaNotebooks();
            Assert.IsFalse(notebookB.Contains(notebook1));
            Assert.IsTrue(notebookB.Contains(notebook2));

        }
        [TestMethod]
        public void AltaBajaModificacionNotebookTEST()
        {


            principal.AltaNotebook(notebook1);
            principal.AltaNotebook(notebook2);
            principal.AltaNotebook(notebook3);
            principal.AltaNotebook(notebook4);

            var NotebookIniciada = principal.DevolverListaNotebooks();
            Assert.IsTrue(NotebookIniciada.Contains(notebook1));
            Assert.IsTrue(NotebookIniciada.Contains(notebook2));
            Assert.IsTrue(NotebookIniciada.Contains(notebook3));
            Assert.IsTrue(NotebookIniciada.Contains(notebook4));

            notebook1.marca_producto = "Mac";
            principal.ModNote(notebook1);
            var NotebookModificada = context.Notebooks.Find(notebook1.id);
            Assert.AreEqual("Mac", NotebookModificada.marca_producto);

            principal.BajaNotebook(notebook3);
            var notebookBaja = principal.DevolverListaNotebooks();
            Assert.IsTrue(notebookBaja.Contains(notebook1));
            Assert.IsTrue(notebookBaja.Contains(notebook2));
            Assert.IsFalse(notebookBaja.Contains(notebook3));

        }

        [TestMethod]
        public void AltaCeluNuevoTest()
        {

            principal.AltaCeluNuevo(celularNuevo1);
            var celularesNuevos = principal.DevolverListaCelusNuevos();

            Assert.IsTrue(celularesNuevos.Contains(celularNuevo1));
        }
    
        [TestMethod]
        public void BajaCeluNuevoTest()
        {
            principal.AltaCeluNuevo(celularNuevo1);
            principal.AltaCeluNuevo(celularNuevo2);

            principal.BajaCeluNuevo(celularNuevo1);

            var celularesNuevos = principal.DevolverListaCelusNuevos();
            Assert.IsFalse(celularesNuevos.Contains(celularNuevo1));
            Assert.IsTrue(celularesNuevos.Contains(celularNuevo2));

        }

        [TestMethod]
        public void ModificacionCeluNuevoTest()
        {
            principal.AltaCeluNuevo(celularNuevo1);
            celularNuevo1.marca_producto = "Marca modificado";

            principal.ModificacionCeluNuevo(celularNuevo1);

            var celularesNuevos = principal.DevolverListaCelusNuevos();
            Assert.IsTrue(celularesNuevos.Any(x => x.marca_producto == "Marca1 Modificado"));
        }

        [TestMethod]
        public void AltaCeluUsadoTest()
        {
            principal.AltaCeluUsado(celularUsado1);
            var celularesViejos = principal.DevolverListaCelusUsados();

            Assert.IsTrue(celularesViejos.Contains(celularUsado1));
        }

        [TestMethod]
        public void BajaCelUsadoTest()
        {
            principal.AltaCeluUsado(celularUsado1);
            principal.AltaCeluUsado(celularUsado2);

            principal.BajaCeluUsado(celularUsado1);

            var celularesViejos = principal.DevolverListaCelusUsados();

            Assert.IsFalse(celularesViejos.Contains(celularUsado1));
            Assert.IsTrue(celularesViejos.Contains(celularUsado2));

        }

        [TestMethod]
        public void ModificacionCeluUsadoTest()
        {
            principal.AltaCeluUsado(celularUsado1);
            celularUsado1.nombre_producto = "Nombre modificado";

            principal.ModificacionCeluUsado(celularUsado1);

            var celularesViejos = principal.DevolverListaCelusUsados();
            Assert.IsTrue(celularesViejos.Any(x => x.nombre_producto == "Nombre modificado"));
        }

        [TestMethod()]
        public void DevolverListaProductosTest1()
        {
            principal.AgregarProducto(productos, producto1);
            principal.DevolverListaProductos();
            Assert.AreEqual(Producto.DispStock.Disponible, producto1.disponibilidad);
        }

        [TestMethod()]
        public void DevolverListaProductosTest2()
        {
            principal.AgregarProducto(productos, producto2);
            principal.DevolverListaProductos();
            Assert.AreEqual(19, producto2.stock);
        }

        [TestMethod()]
        public void DevolverListaProductosTest3()
        {
            principal.AgregarProducto(productos, producto2);
            principal.AgregarProducto(productos, producto1);

            principal.DevolverListaProductos();

            Assert.AreEqual(99, producto1.stock);
            Assert.AreEqual(19, producto2.stock);

        }

        [TestMethod]
        public void DevolucionProductosTest()
        {
            principal.AgregarProducto(productos, producto1);
            principal.AgregarProducto(productos, producto2);

            var carrito = productos;
            principal.DevolucionProductos(carrito);

            Assert.AreEqual(Producto.DispStock.Disponible, producto1.disponibilidad);
        }

        [TestMethod]
        public void DevolucionProductosTest2()
        {
            principal.AgregarProducto(productos, producto1);
            principal.AgregarProducto(productos, producto2);

            var carrito = productos;
            principal.DevolucionProductos(carrito);

            Assert.AreEqual(Producto.DispStock.Disponible, producto2.disponibilidad);
            Assert.AreEqual(Producto.DispStock.Disponible, producto1.disponibilidad);

        }


        [TestMethod]
        public void AltaPedidoTest()
        {
            principal.AltaCliente(cliente1);

            principal.AgregarProducto(productos, producto1);
            principal.AgregarProducto(productos, producto2);

            Pedido pedido = new Pedido();
            pedido.fecha_pedido = DateTime.Now;
            pedido.productos = productos;
            pedido.cantidad_productos = pedido.productos.Count();
            pedido.clienteId = cliente1.idCliente;

            principal.AltaPedido(pedido);

            Assert.AreEqual(2, pedido.cantidad_productos);
            Assert.IsTrue(pedido.productos.Contains(producto2));
        }
        [TestMethod]
        public void AltaPedidoTest2()
        {
            principal.AltaCliente(cliente1);

            principal.AgregarProducto(productos, producto3);
            principal.AgregarProducto(productos, producto2);

            Pedido pedido = new Pedido();
            pedido.fecha_pedido = DateTime.Now;
            pedido.productos = productos;
            pedido.cantidad_productos = pedido.productos.Count();
            pedido.clienteId = cliente1.idCliente;

            principal.AltaPedido(pedido);

            Assert.IsFalse(pedido.productos.Contains(producto1));
            Assert.IsTrue(pedido.productos.Contains(producto2));
            Assert.IsTrue(pedido.productos.Contains(producto3));
        }

        [TestMethod]
        public void AltaPedidoTest3()
        {
            principal.AltaCliente(cliente1);

            principal.AgregarProducto(productos, producto2);

            Pedido pedido = new Pedido();
            pedido.fecha_pedido = DateTime.Now;
            pedido.productos = productos;
            pedido.cantidad_productos = pedido.productos.Count();
            pedido.clienteId = cliente1.idCliente;

            principal.AltaPedido(pedido);

            Assert.IsFalse(pedido.productos.Contains(producto1));
            Assert.IsTrue(pedido.productos.Contains(producto2));
            Assert.IsFalse(pedido.productos.Contains(producto3));
        }

        [TestMethod]
        public void DevolverNOTECatalogoTest()
        {
            notebook1.disponibilidad = Producto.DispStock.Disponible;
            notebook2.disponibilidad = Producto.DispStock.NoDisponible;
            notebook3.disponibilidad = Producto.DispStock.Disponible;

            principal.AltaNotebook(notebook1);
            principal.AltaNotebook(notebook2);
            principal.AltaNotebook(notebook3);

            var catalogoNOTE = principal.DevolverNoteCatalogo();


            Assert.IsFalse(catalogoNOTE.Contains(notebook2));
            Assert.IsTrue(catalogoNOTE.Contains(notebook1));
        }

        [TestMethod]
        public void DevolverNOTECatalogoTest2()
        {
            notebook1.disponibilidad = Producto.DispStock.NoDisponible;
            notebook3.disponibilidad = Producto.DispStock.Disponible;

            principal.AltaNotebook(notebook1);
            principal.AltaNotebook(notebook3);

            var catalogoNOTE = principal.DevolverNoteCatalogo();

            Assert.IsFalse(catalogoNOTE.Contains(notebook2));
            Assert.IsFalse(catalogoNOTE.Contains(notebook1));
            Assert.IsTrue(catalogoNOTE.Contains(notebook3));

        }

        [TestMethod]
        public void DevolverNOTECatalogoTest3()
        {
            notebook1.disponibilidad = Producto.DispStock.Disponible;
            notebook2.disponibilidad = Producto.DispStock.Disponible;
            notebook3.disponibilidad = Producto.DispStock.Disponible;

            principal.AltaNotebook(notebook1);
            principal.AltaNotebook(notebook2);
            principal.AltaNotebook(notebook3);

            var catalogoNOTE = principal.DevolverNoteCatalogo();

            Assert.IsTrue(catalogoNOTE.Contains(notebook2));
            Assert.IsTrue(catalogoNOTE.Contains(notebook1));
            Assert.IsTrue(catalogoNOTE.Contains(notebook3));

        }

        [TestMethod]
        public void DevolverCUCatalogoTest()
        {
            celularUsado1.disponibilidad = Producto.DispStock.Disponible;
            celularUsado2.disponibilidad = Producto.DispStock.NoDisponible;

            principal.AltaCeluUsado(celularUsado1);
            principal.AltaCeluUsado(celularUsado2);

            var catalogoCU = principal.DevolverCUCatalogo();


            Assert.IsTrue(catalogoCU.Contains(celularUsado1));
            Assert.IsFalse(catalogoCU.Contains(celularUsado2));
        }
        [TestMethod]
        public void DevolverCUCatalogoTest2()
        {
            celularUsado2.disponibilidad = Producto.DispStock.NoDisponible;

            principal.AltaCeluUsado(celularUsado2);

            var catalogoCU = principal.DevolverCUCatalogo();

            Assert.IsFalse(catalogoCU.Contains(celularUsado1));
            Assert.IsFalse(catalogoCU.Contains(celularUsado2));
        }

        [TestMethod]
        public void DevolverCUCatalogoTest3()
        {
            celularUsado1.disponibilidad = Producto.DispStock.NoDisponible;
            celularUsado2.disponibilidad = Producto.DispStock.NoDisponible;

            principal.AltaCeluUsado(celularUsado2);

            var catalogoCU = principal.DevolverCUCatalogo();

            Assert.IsFalse(catalogoCU.Contains(celularUsado1));
            Assert.IsFalse(catalogoCU.Contains(celularUsado2));
        }

        [TestMethod]
        public void DevolverCNCatalogoTest()
        {
            celularNuevo1.disponibilidad = Producto.DispStock.Disponible;
            celularNuevo2.disponibilidad = Producto.DispStock.Disponible;

            principal.AltaCeluNuevo(celularNuevo1);
            principal.AltaCeluNuevo(celularNuevo2);

            var catalogoCN = principal.DevolverCNCatalogo();

            Assert.IsTrue(catalogoCN.Contains(celularNuevo1));
            Assert.IsTrue(catalogoCN.Contains(celularNuevo2));
        }

        [TestMethod]
        public void DevolverCNCatalogoTest2()
        {
            celularNuevo1.disponibilidad = Producto.DispStock.NoDisponible;
            celularNuevo2.disponibilidad = Producto.DispStock.NoDisponible;

            principal.AltaCeluNuevo(celularNuevo1);
            principal.AltaCeluNuevo(celularNuevo2);

            var catalogoCN = principal.DevolverCNCatalogo();

            Assert.IsFalse(catalogoCN.Contains(celularNuevo1));
            Assert.IsFalse(catalogoCN.Contains(celularNuevo2));
        }

        [TestMethod]
        public void DevolverCNCatalogoTest3()
        {
            celularNuevo1.disponibilidad = Producto.DispStock.NoDisponible;
            celularNuevo2.disponibilidad = Producto.DispStock.Disponible;

            principal.AltaCeluNuevo(celularNuevo1);
            principal.AltaCeluNuevo(celularNuevo2);

            var catalogoCN = principal.DevolverCNCatalogo();

            Assert.IsFalse(catalogoCN.Contains(celularNuevo1));
            Assert.IsTrue(catalogoCN.Contains(celularNuevo2));
        }

    }
}

using System;
using System.Data.Entity;
using System.Linq;
using System.Text;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test.SERVICES
{
    [TestClass]
    public class ProductoServiceTest
    {
        [TestMethod]
        public void FindProductosByKeywordTest()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IProductoService productoService = kernel.Get<IProductoService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    DatosPerfilUsuario datosUsuario = new DatosPerfilUsuario
                    {
                        Nombre = "Vendedor",
                        Apellidos = "Producto",
                        Correo = "producto_" +
                            Guid.NewGuid().ToString("N") +
                            "@example.invalid"
                    };

                    long vendedorId = usuarioService.RegistrarUsuario(
                        "vendedor_" +
                        Guid.NewGuid().ToString("N").Substring(0, 12),
                        "Clave123!",
                        datosUsuario);

                    Categoria categoria = new Categoria
                    {
                        Nombre = "Categoría_" +
                            Guid.NewGuid().ToString("N").Substring(0, 8)
                    };

                    contexto.Set<Categoria>().Add(categoria);
                    contexto.SaveChanges();

                    string palabraClave = "Producto_" +
                        Guid.NewGuid().ToString("N").Substring(0, 8);

                    Producto producto = new Producto
                    {
                        Nombre = palabraClave + "_Prueba",
                        FechaAlta = DateTime.UtcNow,
                        VendedorId = vendedorId,
                        CategoriaId = categoria.CategoriaId
                    };

                    contexto.Set<Producto>().Add(producto);
                    contexto.SaveChanges();

                    Block<ProductoDto> productosEncontrados =
                        productoService.FindProductosByKeyword(
                            palabraClave,
                            1,
                            10);

                    Assert.IsNotNull(productosEncontrados);
                    Assert.AreEqual(1, productosEncontrados.items.Count);
                    Assert.AreEqual(
                        producto.ProductoId,
                        productosEncontrados.items[0].ProductoId);
                    Assert.AreEqual(
                        producto.Nombre,
                        productosEncontrados.items[0].Nombre);

                    Assert.IsFalse(productosEncontrados.existMoreItems);

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }

        [TestMethod]
        public void BusquedasCompartenPaginasYExpulsanLaMenosReciente()
        {
            using (IKernel kernel = TestManager.ConfigureNInjectKernel())
            {
                var contexto = kernel.Get<DbContext>();
                var catalogo = kernel.Get<IProductoService>();
                var otraPeticion = kernel.Get<IProductoService>();
                var usuarioService = kernel.Get<IUsuarioService>();
                string prefijo = "cache" + Guid.NewGuid().ToString("N").Substring(0, 12);

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    long vendedorId = usuarioService.RegistrarUsuario(prefijo, "Clave123!", new DatosPerfilUsuario
                    {
                        Nombre = "Vendedor",
                        Apellidos = "Caché",
                        Correo = prefijo + "@example.invalid"
                    });
                    var categoria = new Categoria { Nombre = prefijo };
                    contexto.Set<Categoria>().Add(categoria);
                    contexto.SaveChanges();

                    for (int i = 1; i <= 2; i++)
                    {
                        contexto.Set<Producto>().Add(new Producto
                        {
                            Nombre = prefijo + i,
                            VendedorId = vendedorId,
                            CategoriaId = categoria.CategoriaId,
                            FechaAlta = new DateTime(2026, 1, i)
                        });
                    }
                    contexto.SaveChanges();

                    var registroSql = new StringBuilder();
                    contexto.Database.Log = mensaje => registroSql.Append(mensaje);

                    var primera = catalogo.FindProductosByKeyword(prefijo, 1, 1);
                    Assert.AreEqual(prefijo + "2", primera.items.Single().Nombre);
                    Assert.IsTrue(primera.existMoreItems);
                    Assert.IsTrue(registroSql.Length > 0);
                    primera.items.Single().Nombre = "Modificado fuera de la caché";

                    registroSql.Clear();
                    Assert.AreEqual(prefijo + "2", otraPeticion.FindProductosByKeyword(prefijo, 1, 1).items.Single().Nombre);
                    var segunda = otraPeticion.FindProductosByKeyword(prefijo, 2, 1);
                    Assert.AreEqual(prefijo + "1", segunda.items.Single().Nombre);
                    Assert.IsFalse(segunda.existMoreItems);
                    Assert.AreEqual(0, registroSql.Length);

                    for (int i = 1; i <= 4; i++)
                    {
                        catalogo.FindProductosByKeyword(prefijo + "_ausente_" + i, 1, 1);
                    }
                    otraPeticion.FindProductosByKeyword(prefijo, 1, 1);
                    catalogo.FindProductosByKeyword(prefijo + "_ausente_5", 1, 1);

                    registroSql.Clear();
                    catalogo.FindProductosByKeyword(prefijo, 1, 1);
                    catalogo.FindProductosByKeyword(prefijo + "_ausente_2", 1, 1);
                    Assert.AreEqual(0, registroSql.Length);
                    catalogo.FindProductosByKeyword(prefijo + "_ausente_1", 1, 1);
                    Assert.IsTrue(registroSql.Length > 0);

                    transaccion.Rollback();
                }
            }
        }

        [TestMethod]
        public void FindByIdTest()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IProductoService productoService = kernel.Get<IProductoService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    DatosPerfilUsuario datosUsuario = new DatosPerfilUsuario
                    {
                        Nombre = "Vendedor",
                        Apellidos = "Búsqueda",
                        Correo = "busqueda_" +
                            Guid.NewGuid().ToString("N") +
                            "@example.invalid"
                    };

                    long vendedorId = usuarioService.RegistrarUsuario(
                        "busqueda_" +
                        Guid.NewGuid().ToString("N").Substring(0, 12),
                        "Clave123!",
                        datosUsuario);

                    Categoria categoria = new Categoria
                    {
                        Nombre = "CategoríaBúsqueda_" +
                            Guid.NewGuid().ToString("N").Substring(0, 8)
                    };

                    contexto.Set<Categoria>().Add(categoria);
                    contexto.SaveChanges();

                    Producto producto = new Producto
                    {
                        Nombre = "Producto de prueba",
                        FechaAlta = DateTime.UtcNow,
                        VendedorId = vendedorId,
                        CategoriaId = categoria.CategoriaId
                    };

                    contexto.Set<Producto>().Add(producto);
                    contexto.SaveChanges();

                    Producto productoEncontrado =
                        productoService.FindById(producto.ProductoId);

                    Assert.IsNotNull(productoEncontrado);
                    Assert.AreEqual(
                        producto.ProductoId,
                        productoEncontrado.ProductoId);
                    Assert.AreEqual(
                        producto.Nombre,
                        productoEncontrado.Nombre);
                    Assert.AreEqual(
                        producto.VendedorId,
                        productoEncontrado.VendedorId);
                    Assert.AreEqual(
                        producto.CategoriaId,
                        productoEncontrado.CategoriaId);

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }
    }
}

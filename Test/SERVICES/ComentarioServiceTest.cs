using System;
using System.Data.Entity;
using System.Linq;
using System.Collections.Generic;
using Castle.Core.Internal;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Test.SERVICES
{
    [TestClass]
    public class ComentarioServiceTest
    {

        [TestMethod]
        public void DeleteComentarioEliminaElComentarioDelAutor()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IComentarioService comentarioService = kernel.Get<IComentarioService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(
                        contexto,
                        usuarioService);

                    Comentario comentario = new Comentario
                    {
                        ProductoId = producto.ProductoId,
                        AutorId = producto.VendedorId,
                        Texto = "Comentario para eliminar",
                        FechaCreacion = DateTime.UtcNow,
                        EnRevision = false
                    };

                    contexto.Set<Comentario>().Add(comentario);
                    contexto.SaveChanges();

                    comentarioService.DeleteComentario(
                        producto.VendedorId,
                        comentario.ComentarioId);

                    Comentario comentarioEliminado = contexto.Set<Comentario>()
                        .SingleOrDefault(c =>
                            c.ComentarioId == comentario.ComentarioId);

                    Assert.IsNull(comentarioEliminado);

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }

        [TestMethod]
        public void DeleteComentarioEliminaReportesYConservaLaEtiqueta()
        {
            using (IKernel kernel = TestManager.ConfigureNInjectKernel())
            {
                var contexto = kernel.Get<DbContext>();
                var comentarioService = kernel.Get<IComentarioService>();
                var usuarioService = kernel.Get<IUsuarioService>();
                var reporteService = kernel.Get<IReporteService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(contexto, usuarioService);
                    long autorId = CrearUsuario(usuarioService, "autor");
                    string nombreEtiqueta = "borrado" + Guid.NewGuid().ToString("N");
                    long comentarioId = comentarioService.CreateComentario(
                        autorId, producto.ProductoId, "Comentario con reporte",
                        new List<string> { nombreEtiqueta });
                    long reporteId = reporteService.ReportarComentario(
                        producto.VendedorId, comentarioId, "Motivo de prueba", 3);

                    Assert.AreEqual("Comentario con reporte", comentarioService.find(comentarioId).Texto);

                    comentarioService.DeleteComentario(autorId, comentarioId);

                    Assert.IsFalse(contexto.Set<Comentario>().Any(c => c.ComentarioId == comentarioId));
                    Assert.IsFalse(contexto.Set<Reporte>().Any(r => r.ReporteId == reporteId));
                    Assert.IsTrue(contexto.Set<Etiqueta>().Any(e => e.Nombre == nombreEtiqueta));
                    transaccion.Rollback();
                }
            }
        }

        [TestMethod]
        [ExpectedException(typeof(UnauthorizedAccessException))]
        public void DeleteComentarioRechazaUnUsuarioQueNoEsElAutor()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IComentarioService comentarioService = kernel.Get<IComentarioService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(
                        contexto,
                        usuarioService);

                    long otroUsuarioId = CrearUsuario(
                        usuarioService,
                        "otro");

                    Comentario comentario = new Comentario
                    {
                        ProductoId = producto.ProductoId,
                        AutorId = producto.VendedorId,
                        Texto = "Comentario protegido",
                        FechaCreacion = DateTime.UtcNow,
                        EnRevision = false
                    };

                    contexto.Set<Comentario>().Add(comentario);
                    contexto.SaveChanges();

                    comentarioService.DeleteComentario(
                            otroUsuarioId,
                            comentario.ComentarioId);

                    Assert.IsNotNull(
                        contexto.Set<Comentario>()
                            .SingleOrDefault(c =>
                                c.ComentarioId == comentario.ComentarioId));

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }

        [TestMethod]
        public void UpdateComentarioActualizaElTextoYConservaElAutor()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IComentarioService comentarioService = kernel.Get<IComentarioService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(
                        contexto,
                        usuarioService);

                    Comentario comentario = new Comentario
                    {
                        ProductoId = producto.ProductoId,
                        AutorId = producto.VendedorId,
                        Texto = "Texto original",
                        FechaCreacion = DateTime.UtcNow,
                        EnRevision = false
                    };

                    contexto.Set<Comentario>().Add(comentario);
                    contexto.SaveChanges();

                    comentarioService.UpdateComentario(
                        producto.VendedorId,
                        "Texto actualizado",
                        comentario.ComentarioId);

                    Comentario comentarioActualizado = contexto.Set<Comentario>()
                        .Single(c =>
                            c.ComentarioId == comentario.ComentarioId);

                    Assert.AreEqual(
                        "Texto actualizado",
                        comentarioActualizado.Texto);

                    Assert.AreEqual(
                        producto.VendedorId,
                        comentarioActualizado.AutorId);

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }

        [TestMethod]
        public void FindComentariosByProductoDevuelveComentariosPaginados()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IComentarioService comentarioService = kernel.Get<IComentarioService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(
                        contexto,
                        usuarioService);

                    DateTime fechaAntigua = DateTime.UtcNow.AddMinutes(-2);
                    DateTime fechaReciente = DateTime.UtcNow;

                    Comentario comentarioAntiguo = new Comentario
                    {
                        ProductoId = producto.ProductoId,
                        AutorId = producto.VendedorId,
                        Texto = "Comentario antiguo",
                        FechaCreacion = fechaAntigua,
                        EnRevision = false
                    };

                    Comentario comentarioReciente = new Comentario
                    {
                        ProductoId = producto.ProductoId,
                        AutorId = producto.VendedorId,
                        Texto = "Comentario reciente",
                        FechaCreacion = fechaReciente,
                        EnRevision = false
                    };

                    contexto.Set<Comentario>().Add(comentarioAntiguo);
                    contexto.Set<Comentario>().Add(comentarioReciente);
                    contexto.SaveChanges();

                    Block<ComentarioDto> primeraPagina =
                        comentarioService.FindComentariosByProducto(
                            producto.ProductoId,
                            1,
                            1);

                    Block<ComentarioDto> segundaPagina =
                        comentarioService.FindComentariosByProducto(
                            producto.ProductoId,
                            2,
                            1);

                    Block<ComentarioDto> terceraPagina =
                        comentarioService.FindComentariosByProducto(
                            producto.ProductoId,
                            3,
                            1);

                    Assert.AreEqual(1, primeraPagina.items.Count);
                    Assert.AreEqual(1, segundaPagina.items.Count);

                    Assert.AreEqual(
                        comentarioReciente.Texto,
                        primeraPagina.items[0].Texto);

                    Assert.AreEqual(
                        comentarioAntiguo.Texto,
                        segundaPagina.items[0].Texto);

                    Assert.IsFalse(segundaPagina.existMoreItems);

                    Assert.IsTrue(terceraPagina.items.IsNullOrEmpty());

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }

        [TestMethod]
        [ExpectedException(typeof(UnauthorizedAccessException))]
        public void UpdateComentarioRechazaUnUsuarioQueNoEsElAutor()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IComentarioService comentarioService = kernel.Get<IComentarioService>();
                IUsuarioService usuarioService = kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion = contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(
                        contexto,
                        usuarioService);

                    long otroUsuarioId = CrearUsuario(
                        usuarioService,
                        "otro_usuario");

                    Comentario comentario = new Comentario
                    {
                        ProductoId = producto.ProductoId,
                        AutorId = producto.VendedorId,
                        Texto = "Texto original",
                        FechaCreacion = DateTime.UtcNow,
                        EnRevision = false
                    };

                    contexto.Set<Comentario>().Add(comentario);
                    contexto.SaveChanges();

                    comentarioService.UpdateComentario(
                        otroUsuarioId,
                        "Texto modificado por otro usuario",
                        comentario.ComentarioId);

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }

        [TestMethod]
        public void CreateComentarioRechazaAlVendedorYGuardaElComentarioDelComprador()
        {
            IKernel kernel = TestManager.ConfigureNInjectKernel();

            try
            {
                DbContext contexto = kernel.Get<DbContext>();
                IComentarioService comentarioService =
                    kernel.Get<IComentarioService>();
                IUsuarioService usuarioService =
                    kernel.Get<IUsuarioService>();

                using (DbContextTransaction transaccion =
                    contexto.Database.BeginTransaction())
                {
                    Producto producto = CrearProducto(
                        contexto,
                        usuarioService);

                    string sufijo = Guid.NewGuid()
                        .ToString("N")
                        .Substring(0, 8);

                    List<string> nombresEtiquetas = new List<string>
                    {
                        "Tecnologia_" + sufijo,
                        "Oferta_" + sufijo
                    };

                    try
                    {
                        comentarioService.CreateComentario(producto.VendedorId, producto.ProductoId,
                            "Comentario del vendedor", nombresEtiquetas);
                        Assert.Fail("El vendedor pudo comentar su propio producto.");
                    }
                    catch (ComentarioProductoPropioException)
                    {
                        Assert.IsFalse(contexto.Set<Comentario>().Any(c => c.ProductoId == producto.ProductoId));
                        string etiqueta = nombresEtiquetas[0].ToLower();
                        Assert.IsFalse(contexto.Set<Etiqueta>().Any(e => e.Nombre == etiqueta));
                    }

                    long compradorId = CrearUsuario(usuarioService, "comprador");
                    long comentarioId = comentarioService.CreateComentario(
                        compradorId,
                        producto.ProductoId,
                        "Comentario de prueba",
                        nombresEtiquetas);

                    Comentario comentarioGuardado = contexto.Set<Comentario>()
                        .Include(c => c.Etiqueta)
                        .SingleOrDefault(c =>
                            c.ComentarioId == comentarioId);

                    Assert.IsNotNull(comentarioGuardado);
                    Assert.AreEqual(
                        producto.ProductoId,
                        comentarioGuardado.ProductoId);
                    Assert.AreEqual(
                        compradorId,
                        comentarioGuardado.AutorId);
                    Assert.AreEqual(
                        "Comentario de prueba",
                        comentarioGuardado.Texto);
                    Assert.IsFalse(comentarioGuardado.EnRevision);

                    Assert.AreEqual(
                        2,
                        comentarioGuardado.Etiqueta.Count);

                    CollectionAssert.AreEquivalent(
                        nombresEtiquetas
                            .Select(nombre => nombre.ToLower())
                            .ToList(),
                        comentarioGuardado.Etiqueta
                            .Select(etiqueta => etiqueta.Nombre)
                            .ToList());

                    transaccion.Rollback();
                }
            }
            finally
            {
                TestManager.ClearNInjectKernel(kernel);
            }
        }


        private static Producto CrearProducto(
            DbContext contexto,
            IUsuarioService usuarioService)
        {
            long vendedorId = CrearUsuario(
                usuarioService,
                "producto");

            Categoria categoria = new Categoria
            {
                Nombre = "Categoría_" +
                    Guid.NewGuid().ToString("N").Substring(0, 8)
            };

            contexto.Set<Categoria>().Add(categoria);
            contexto.SaveChanges();

            Producto producto = new Producto
            {
                Nombre = "Producto_" +
                    Guid.NewGuid().ToString("N").Substring(0, 8),
                FechaAlta = DateTime.UtcNow,
                VendedorId = vendedorId,
                CategoriaId = categoria.CategoriaId
            };

            contexto.Set<Producto>().Add(producto);
            contexto.SaveChanges();

            return producto;
        }

        private static long CrearUsuario(
            IUsuarioService usuarioService,
            string prefijo)
        {
            DatosPerfilUsuario datosUsuario = new DatosPerfilUsuario
            {
                Nombre = "Usuario",
                Apellidos = "Prueba",
                Correo = prefijo + "_" +
                    Guid.NewGuid().ToString("N") +
                    "@example.invalid"
            };

            return usuarioService.RegistrarUsuario(
                prefijo + "_" +
                Guid.NewGuid().ToString("N").Substring(0, 12),
                "Clave123!",
                datosUsuario);
        }

    }
}

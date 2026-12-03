using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniVentas.Data;
using MiniVentas.Dtos.Comun;
using MiniVentas.Models;
using MiniVentas.Models.Enums;
using MiniVentas.ViewModels.Productos;

namespace MiniVentas.Controllers
{
    [Authorize]
    public class ProductoController : ControladorBase
    {
        private readonly ProductoDao _productoDao;

        public ProductoController(ProductoDao productoDao)
        {
            _productoDao = productoDao;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? busqueda,
            bool? soloActivos,
            int? categoriaId)
        {
            var productos = await _productoDao.Listar(busqueda, soloActivos, categoriaId);
            var categorias = await _productoDao.ListarCategorias();

            var vm = new ProductoIndexViewModel
            {
                Busqueda = busqueda,
                SoloActivos = soloActivos,
                CategoriaId = categoriaId,
                Categorias = categorias,
                Productos = productos
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> HistorialPreciosJson(int id)
        {
            var producto = await _productoDao.ObtenerPorId(id);
            if (producto == null)
                return NotFound(new RespuestaErrorDto("No se encontró el producto solicitado."));

            var historial = await _productoDao.ListarHistorialPrecios(id);

            return Ok(new
            {
                producto = new
                {
                    producto.ProductoId,
                    producto.Sku,
                    producto.Nombre,
                    producto.PrecioVenta,
                    producto.PrecioCosto
                },
                historial = historial.Select(h => new
                {
                    h.HistorialPrecioId,
                    h.PrecioAnterior,
                    h.PrecioNuevo,
                    h.CostoAnterior,
                    h.CostoNuevo,
                    h.UsuarioNombre,
                    h.Motivo,
                    h.CambiadoEnUtc
                })
            });
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCategoria(string? codigo, string? nombre)
        {
            var cod = codigo?.Trim() ?? string.Empty;
            var nom = nombre?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cod) || cod.Length > 24 || string.IsNullOrWhiteSpace(nom) || nom.Length > 80)
            {
                NotificarAviso("Ingresa un código (máx. 24) y nombre (máx. 80) válidos para la categoría.");
                return RedirectToAction(nameof(Index));
            }

            var categoria = new Categoria
            {
                Codigo = cod,
                Nombre = nom
            };

            var resultado = await _productoDao.CrearCategoria(categoria);
            if (resultado == ResultadoOperacionCategoria.Duplicado)
            {
                NotificarAviso("Ya existe una categoría con ese código o nombre.");
                return RedirectToAction(nameof(Index));
            }

            NotificarExito($"Categoría \"{nom}\" creada correctamente.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoCategoria(int id, bool? activo)
        {
            if (id <= 0 || activo is null)
                return BadRequest();

            var resultado = await _productoDao.CambiarEstadoCategoria(id, activo.Value);
            if (resultado == ResultadoOperacionCategoria.NoEncontrado)
                return NotFound();

            if (activo.Value)
                NotificarExito("Categoría activada correctamente.");
            else
                NotificarAviso("Categoría desactivada.");

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View("Formulario", new ProductoFormViewModel { Activo = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ProductoFormViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View("Formulario", modelo);

            var producto = MapearProducto(modelo);
            var resultado = await _productoDao.Crear(producto);

            if (resultado != ResultadoOperacionProducto.Exito)
            {
                AgregarErrorOperacion(resultado, modelo);
                return View("Formulario", modelo);
            }

            NotificarExito($"Producto \"{producto.Nombre.Trim()}\" creado correctamente.");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _productoDao.ObtenerPorId(id);
            if (producto == null)
                return NotFound();

            var modelo = new ProductoFormViewModel
            {
                ProductoId = producto.ProductoId,
                Sku = producto.Sku,
                Nombre = producto.Nombre,
                PrecioVenta = producto.PrecioVenta,
                Activo = producto.Activo
            };
            return View("Formulario", modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ProductoFormViewModel modelo)
        {
            if (id != modelo.ProductoId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View("Formulario", modelo);

            var producto = MapearProducto(modelo);
            var resultado = await _productoDao.Actualizar(producto);

            if (resultado == ResultadoOperacionProducto.NoEncontrado)
                return NotFound();

            if (resultado != ResultadoOperacionProducto.Exito)
            {
                AgregarErrorOperacion(resultado, modelo);
                return View("Formulario", modelo);
            }

            NotificarExito($"Producto \"{producto.Nombre.Trim()}\" actualizado correctamente.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(
            int id,
            bool? activo,
            string? busqueda,
            bool? soloActivos,
            int? categoriaId)
        {
            if (id <= 0 || activo is null)
                return BadRequest();

            var resultado = await _productoDao.CambiarEstado(id, activo.Value);
            if (resultado == ResultadoOperacionProducto.NoEncontrado)
                return NotFound();

            if (activo.Value)
                NotificarExito("Producto activado correctamente.");
            else
                NotificarAviso("Producto desactivado.");

            return RedirectToAction(nameof(Index), new { busqueda, soloActivos, categoriaId });
        }

        private static Producto MapearProducto(ProductoFormViewModel modelo) => new()
        {
            ProductoId = modelo.ProductoId,
            Sku = modelo.Sku,
            Nombre = modelo.Nombre,
            PrecioVenta = modelo.PrecioVenta!.Value,
            Activo = modelo.Activo
        };

        private void AgregarErrorOperacion(ResultadoOperacionProducto resultado, ProductoFormViewModel modelo)
        {
            if (resultado == ResultadoOperacionProducto.SkuDuplicado)
            {
                ModelState.AddModelError(
                    nameof(modelo.Sku),
                    modelo.EsEdicion
                        ? "El código SKU ya pertenece a otro producto."
                        : "El código SKU ya se encuentra registrado en otro producto.");
            }
            else if (resultado == ResultadoOperacionProducto.CodigoBarrasDuplicado)
            {
                ModelState.AddModelError(
                    nameof(modelo.CodigoBarras),
                    "El código de barras ya pertenece a otro producto.");
            }
            else if (resultado == ResultadoOperacionProducto.CategoriaInvalida)
            {
                ModelState.AddModelError(
                    nameof(modelo.CategoriaId),
                    "La categoría seleccionada no existe o está inactiva.");
            }
        }
    }
}

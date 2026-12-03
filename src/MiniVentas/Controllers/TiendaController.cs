using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniVentas.Data;
using MiniVentas.Models;
using MiniVentas.Models.Enums;
using MiniVentas.ViewModels.Tiendas;

namespace MiniVentas.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class TiendaController : Controller
    {
        private readonly TiendaDao _tiendaDao;

        public TiendaController(TiendaDao tiendaDao)
        {
            _tiendaDao = tiendaDao;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? busqueda, bool? soloActivos)
        {
            var tiendas = await _tiendaDao.Listar(busqueda, soloActivos);
            var vm = new TiendaIndexViewModel
            {
                Busqueda = busqueda,
                SoloActivos = soloActivos,
                Tiendas = tiendas
            };
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var (serieBoleta, serieFactura) = await _tiendaDao.SugerirProximasSeries();
            return View("Formulario", new TiendaFormViewModel
            {
                SerieBoleta = serieBoleta,
                SerieFactura = serieFactura,
                Activo = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(TiendaFormViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View("Formulario", modelo);

            var tienda = new Tienda
            {
                Codigo = modelo.Codigo,
                Nombre = modelo.Nombre,
                Direccion = modelo.Direccion,
                Telefono = modelo.Telefono,
                SerieBoleta = modelo.SerieBoleta,
                SerieFactura = modelo.SerieFactura,
                Activo = modelo.Activo
            };

            var resultado = await _tiendaDao.Crear(tienda);
            if (resultado == ResultadoOperacionTienda.CodigoDuplicado)
            {
                ModelState.AddModelError(nameof(modelo.Codigo), "El código de tienda ya se encuentra registrado.");
                return View("Formulario", modelo);
            }

            if (resultado == ResultadoOperacionTienda.SerieDuplicada)
            {
                ModelState.AddModelError(string.Empty, "Una de las series de comprobante (Boleta o Factura) ya está asignada a otra tienda.");
                return View("Formulario", modelo);
            }

            if (resultado == ResultadoOperacionTienda.SerieInvalida)
            {
                ModelState.AddModelError(string.Empty, "Verifica el formato de las series (Boleta: B001, Factura: F001).");
                return View("Formulario", modelo);
            }

            TempData["Exito"] = $"Tienda \"{tienda.Nombre.Trim().ToUpperInvariant()}\" creada correctamente con series {tienda.SerieBoleta!.Trim().ToUpperInvariant()} / {tienda.SerieFactura!.Trim().ToUpperInvariant()}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var tienda = await _tiendaDao.ObtenerPorId(id);
            if (tienda == null)
                return NotFound();

            var modelo = new TiendaFormViewModel
            {
                TiendaId = tienda.TiendaId,
                Codigo = tienda.Codigo,
                Nombre = tienda.Nombre,
                Direccion = tienda.Direccion,
                Telefono = tienda.Telefono,
                SerieBoleta = tienda.SerieBoleta,
                CorrelativoBoleta = tienda.CorrelativoBoleta,
                SerieFactura = tienda.SerieFactura,
                CorrelativoFactura = tienda.CorrelativoFactura,
                Activo = tienda.Activo
            };

            return View("Formulario", modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, TiendaFormViewModel modelo)
        {
            if (id != modelo.TiendaId)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await CargarDatosSoloLectura(id, modelo);
                return View("Formulario", modelo);
            }

            var tienda = new Tienda
            {
                TiendaId = id,
                Codigo = modelo.Codigo,
                Nombre = modelo.Nombre,
                Direccion = modelo.Direccion,
                Telefono = modelo.Telefono,
                Activo = modelo.Activo
            };

            var resultado = await _tiendaDao.Actualizar(tienda);
            if (resultado == ResultadoOperacionTienda.CodigoDuplicado)
            {
                ModelState.AddModelError(nameof(modelo.Codigo), "El código de tienda ya pertenece a otra sucursal.");
                await CargarDatosSoloLectura(id, modelo);
                return View("Formulario", modelo);
            }

            if (resultado == ResultadoOperacionTienda.UltimaTiendaActiva)
            {
                ModelState.AddModelError(nameof(modelo.Activo), "No puedes desactivar la única tienda activa del sistema.");
                await CargarDatosSoloLectura(id, modelo);
                return View("Formulario", modelo);
            }

            if (resultado == ResultadoOperacionTienda.NoEncontrado)
                return NotFound();

            TempData["Exito"] = $"Tienda \"{tienda.Nombre.Trim().ToUpperInvariant()}\" actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, bool activo, string? busqueda, bool? soloActivos)
        {
            var resultado = await _tiendaDao.CambiarEstado(id, activo);

            if (resultado == ResultadoOperacionTienda.UltimaTiendaActiva)
            {
                TempData["Aviso"] = "No se puede desactivar la única tienda activa del sistema.";
            }
            else if (resultado == ResultadoOperacionTienda.Exito)
            {
                TempData["Exito"] = activo
                    ? "Tienda activada correctamente."
                    : "Tienda desactivada correctamente.";
            }
            else
            {
                TempData["Aviso"] = "No se encontró la tienda solicitada.";
            }

            return RedirectToAction(nameof(Index), new { busqueda, soloActivos });
        }

        private async Task CargarDatosSoloLectura(int id, TiendaFormViewModel modelo)
        {
            var actual = await _tiendaDao.ObtenerPorId(id);
            if (actual == null)
                return;

            modelo.SerieBoleta = actual.SerieBoleta;
            modelo.CorrelativoBoleta = actual.CorrelativoBoleta;
            modelo.SerieFactura = actual.SerieFactura;
            modelo.CorrelativoFactura = actual.CorrelativoFactura;
        }
    }
}
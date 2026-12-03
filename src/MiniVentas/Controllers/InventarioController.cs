using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniVentas.Data;
using MiniVentas.Dtos.Inventario;
using MiniVentas.Models.Enums;
using MiniVentas.Security;
using MiniVentas.ViewModels.Inventario;

namespace MiniVentas.Controllers
{
    [Authorize]
    public class InventarioController : ControladorBase
    {
        private readonly InventarioDao _inventarioDao;
        private readonly ProductoDao _productoDao;
        private readonly TiendaDao _tiendaDao;

        public InventarioController(
            InventarioDao inventarioDao,
            ProductoDao productoDao,
            TiendaDao tiendaDao)
        {
            _inventarioDao = inventarioDao;
            _productoDao = productoDao;
            _tiendaDao = tiendaDao;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? tiendaId,
            string? busqueda,
            int? categoriaId,
            string? estadoStock)
        {
            bool esAdmin = User.IsInRole("ADMIN");
            var tiendas = await _tiendaDao.Listar(soloActivos: true);

            int? tiendaSeleccionadaId = esAdmin
                ? (tiendaId ?? tiendas.FirstOrDefault()?.TiendaId)
                : SesionUsuario.ObtenerTiendaId(User);

            var tiendaSeleccionada = tiendaSeleccionadaId.HasValue
                ? tiendas.FirstOrDefault(t => t.TiendaId == tiendaSeleccionadaId.Value)
                : null;

            if (esAdmin && tiendaSeleccionada == null && tiendas.Count > 0)
            {
                tiendaSeleccionada = tiendas[0];
                tiendaSeleccionadaId = tiendaSeleccionada.TiendaId;
            }

            var vm = new InventarioIndexViewModel
            {
                TiendaId = tiendaSeleccionadaId,
                Busqueda = busqueda,
                CategoriaId = categoriaId,
                EstadoStock = estadoStock,
                EsAdmin = esAdmin,
                TiendaSeleccionada = tiendaSeleccionada,
                Tiendas = esAdmin ? tiendas : [],
                Categorias = await _productoDao.ListarCategorias(),
                TiposMovimientoManuales = esAdmin
                    ? await _inventarioDao.ListarTiposMovimiento(soloManuales: true)
                    : []
            };

            if (tiendaSeleccionadaId.HasValue)
            {
                vm.Items = await _inventarioDao.ListarStockPorTienda(
                    tiendaSeleccionadaId.Value,
                    busqueda,
                    categoriaId,
                    estadoStock);
            }

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Kardex(
            int? tiendaId,
            int? productoId,
            byte? tipoMovimientoId,
            string? busqueda,
            DateOnly? fechaDesde,
            DateOnly? fechaHasta)
        {
            bool esAdmin = User.IsInRole("ADMIN");
            int? tiendaFiltro = esAdmin ? tiendaId : SesionUsuario.ObtenerTiendaId(User);

            string? productoEtiqueta = null;
            if (productoId.HasValue)
            {
                var producto = await _productoDao.ObtenerPorId(productoId.Value);
                if (producto != null)
                {
                    productoEtiqueta = $"{producto.Sku} · {producto.Nombre}";
                }
            }

            var vm = new KardexIndexViewModel
            {
                TiendaId = esAdmin ? tiendaId : null,
                ProductoId = productoId,
                ProductoEtiqueta = productoEtiqueta,
                TipoMovimientoId = tipoMovimientoId,
                Busqueda = busqueda,
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta,
                EsAdmin = esAdmin,
                Tiendas = esAdmin ? await _tiendaDao.Listar() : [],
                TiposMovimiento = await _inventarioDao.ListarTiposMovimiento()
            };

            if (esAdmin || tiendaFiltro.HasValue)
            {
                vm.Movimientos = await _inventarioDao.ListarKardex(
                    tiendaFiltro,
                    productoId,
                    tipoMovimientoId,
                    busqueda,
                    fechaDesde,
                    fechaHasta);
            }

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarMovimiento(
            int tiendaId,
            int productoId,
            byte tipoMovimientoId,
            decimal? cantidad,
            string? referencia,
            string? observacion,
            string? busqueda,
            int? categoriaId,
            string? estadoStock)
        {
            if (tiendaId <= 0 || productoId <= 0 || tipoMovimientoId == 0 || !cantidad.HasValue || cantidad.Value <= 0)
            {
                NotificarAviso("Completa los datos válidos del movimiento (cantidad mayor a cero).");
                return RedirectToAction(nameof(Index), new { tiendaId, busqueda, categoriaId, estadoStock });
            }

            var resultado = await _inventarioDao.RegistrarMovimiento(new RegistroMovimientoStockDto
            {
                TiendaId = tiendaId,
                ProductoId = productoId,
                TipoMovimientoId = tipoMovimientoId,
                Cantidad = cantidad.Value,
                Referencia = referencia,
                Observacion = observacion,
                UsuarioId = SesionUsuario.ObtenerUsuarioId(User)
            });

            if (resultado == ResultadoOperacionInventario.Exito)
            {
                NotificarExito("Movimiento de inventario registrado correctamente.");
            }
            else
            {
                NotificarAviso(ObtenerMensajeError(resultado));
            }

            return RedirectToAction(nameof(Index), new { tiendaId, busqueda, categoriaId, estadoStock });
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarStockMinimo(
            int tiendaId,
            int productoId,
            decimal? stockMinimo,
            string? busqueda,
            int? categoriaId,
            string? estadoStock)
        {
            if (tiendaId <= 0 || productoId <= 0 || !stockMinimo.HasValue || stockMinimo.Value < 0)
            {
                NotificarAviso("Ingresa un stock mínimo válido (mayor o igual a cero).");
                return RedirectToAction(nameof(Index), new { tiendaId, busqueda, categoriaId, estadoStock });
            }

            var resultado = await _inventarioDao.ActualizarStockMinimo(tiendaId, productoId, stockMinimo.Value);
            if (resultado == ResultadoOperacionInventario.Exito)
            {
                NotificarExito("Stock mínimo actualizado correctamente.");
            }
            else
            {
                NotificarAviso(ObtenerMensajeError(resultado));
            }

            return RedirectToAction(nameof(Index), new { tiendaId, busqueda, categoriaId, estadoStock });
        }

        private static string ObtenerMensajeError(ResultadoOperacionInventario resultado) => resultado switch
        {
            ResultadoOperacionInventario.StockInsuficiente => "Stock insuficiente en la tienda para registrar esa salida o ajuste negativo.",
            ResultadoOperacionInventario.CantidadInvalida => "La cantidad del movimiento debe ser mayor a cero.",
            ResultadoOperacionInventario.TiendaInvalida => "La tienda seleccionada no existe o se encuentra inactiva.",
            ResultadoOperacionInventario.ProductoInvalido => "El producto no existe o no controla stock en inventario.",
            ResultadoOperacionInventario.TipoMovimientoInvalido => "El tipo de movimiento seleccionado no es válido.",
            ResultadoOperacionInventario.StockMinimoInvalido => "El stock mínimo no puede ser negativo.",
            _ => "No se pudo completar la operación de inventario."
        };
    }
}

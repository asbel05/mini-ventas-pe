using MiniVentas.Dtos.Ventas;
using MiniVentas.Models;

namespace MiniVentas.ViewModels.Ventas
{
    public class VentaIndexViewModel
    {
        public string? Busqueda { get; set; }
        public int? TiendaId { get; set; }
        public DateOnly? FechaDesde { get; set; }
        public DateOnly? FechaHasta { get; set; }

        public bool EsAdmin { get; set; }
        public List<Tienda> Tiendas { get; set; } = [];
        public List<VentaResumenDto> Ventas { get; set; } = [];

        public bool TieneFiltrosActivos =>
            !string.IsNullOrWhiteSpace(Busqueda)
            || TiendaId.HasValue
            || FechaDesde.HasValue
            || FechaHasta.HasValue;

        public decimal TotalAcumulado => Ventas
            .Where(v => v.PedidoEstadoCodigo == "CONFIRMADO")
            .Sum(v => v.Total);
    }
}

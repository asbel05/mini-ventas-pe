using MiniVentas.Models;

namespace MiniVentas.Dtos.Inventario
{
    public class StockTiendaDto
    {
        public int TiendaId { get; set; }
        public string TiendaCodigo { get; set; } = string.Empty;
        public string TiendaNombre { get; set; } = string.Empty;
        public int ProductoId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string? CodigoBarras { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Marca { get; set; }
        public int? CategoriaId { get; set; }
        public string? CategoriaNombre { get; set; }
        public string UnidadMedida { get; set; } = "NIU";
        public decimal PrecioVenta { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }
        public DateTime? ActualizadoEnUtc { get; set; }

        public string EstadoStockCodigo => StockActual <= 0
            ? "AGOTADO"
            : StockActual <= StockMinimo
                ? "BAJO"
                : "DISPONIBLE";

        public DateTime? ActualizadoEnPeru => ActualizadoEnUtc.HasValue
            ? ZonaHorariaPeru.ConvertirDesdeUtc(ActualizadoEnUtc.Value)
            : null;
    }
}

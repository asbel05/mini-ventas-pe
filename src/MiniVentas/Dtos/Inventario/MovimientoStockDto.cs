using MiniVentas.Models;

namespace MiniVentas.Dtos.Inventario
{
    public class MovimientoStockDto
    {
        public int MovimientoStockId { get; set; }
        public DateTime RegistradoEnUtc { get; set; }
        public int TiendaId { get; set; }
        public string TiendaCodigo { get; set; } = string.Empty;
        public string TiendaNombre { get; set; } = string.Empty;
        public int ProductoId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductoNombre { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = "NIU";
        public byte TipoMovimientoId { get; set; }
        public string TipoCodigo { get; set; } = string.Empty;
        public string TipoNombre { get; set; } = string.Empty;
        public short Signo { get; set; }
        public decimal CantidadDelta { get; set; }
        public decimal StockAnterior { get; set; }
        public decimal StockPosterior { get; set; }
        public int? PedidoId { get; set; }
        public string? Referencia { get; set; }
        public string? Observacion { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;

        public DateTime FechaHoraPeru => ZonaHorariaPeru.ConvertirDesdeUtc(RegistradoEnUtc);
        public string? PedidoCodigo => PedidoId.HasValue ? $"PED-{PedidoId.Value:D6}" : null;
    }
}

using MiniVentas.Models;

namespace MiniVentas.Dtos.Productos
{
    public class HistorialPrecioDto
    {
        public int HistorialPrecioId { get; set; }
        public int ProductoId { get; set; }
        public decimal PrecioAnterior { get; set; }
        public decimal PrecioNuevo { get; set; }
        public decimal? CostoAnterior { get; set; }
        public decimal? CostoNuevo { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public string? Motivo { get; set; }
        public DateTime CambiadoEnUtc { get; set; }

        public DateTime FechaHoraPeru => ZonaHorariaPeru.ConvertirDesdeUtc(CambiadoEnUtc);
    }
}

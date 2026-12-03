namespace MiniVentas.Dtos.Inventario
{
    public class TipoMovimientoStockDto
    {
        public byte TipoMovimientoId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public short Signo { get; set; }
    }
}

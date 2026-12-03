namespace MiniVentas.Dtos.Inventario
{
    public class RegistroMovimientoStockDto
    {
        public int TiendaId { get; set; }
        public int ProductoId { get; set; }
        public byte TipoMovimientoId { get; set; }
        public decimal Cantidad { get; set; }
        public string? Referencia { get; set; }
        public string? Observacion { get; set; }
        public int? UsuarioId { get; set; }
    }
}

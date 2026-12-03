namespace MiniVentas.Dtos.Ventas
{
    public class ProductoPosDto
    {
        public int ProductoId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioVenta { get; set; }
    }
}

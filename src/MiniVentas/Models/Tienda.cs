namespace MiniVentas.Models
{
    public class Tienda
    {
        public int TiendaId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public bool Activo { get; set; }
        public string? SerieBoleta { get; set; }
        public int CorrelativoBoleta { get; set; }
        public string? SerieFactura { get; set; }
        public int CorrelativoFactura { get; set; }
        public int TotalVendedores { get; set; }
    }
}
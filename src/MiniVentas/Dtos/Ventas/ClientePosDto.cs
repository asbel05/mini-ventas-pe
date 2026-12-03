namespace MiniVentas.Dtos.Ventas
{
    public class ClientePosDto
    {
        public int ClienteId { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }
}

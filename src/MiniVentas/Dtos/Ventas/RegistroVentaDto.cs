namespace MiniVentas.Dtos.Ventas
{
    public class RegistroVentaDto
    {
        public Guid OperacionId { get; set; }
        public int TiendaId { get; set; }
        public int VendedorId { get; set; }
        public int ClienteId { get; set; }
        public string TipoComprobante { get; set; } = string.Empty;
        public List<RegistroVentaDetalleDto> Detalles { get; set; } = [];
        public List<RegistroVentaPagoDto> Pagos { get; set; } = [];
        public RegistroVentaEnvioDto? Envio { get; set; }
    }

    public class RegistroVentaDetalleDto
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
    }

    public class RegistroVentaPagoDto
    {
        public byte MedioPagoId { get; set; }
        public decimal Monto { get; set; }
        public string? Referencia { get; set; }
    }

    public class RegistroVentaEnvioDto
    {
        public string PuntoLlegada { get; set; } = string.Empty;
        public string Modalidad { get; set; } = "PRIVADO";
        public int? TransportistaId { get; set; }
        public DateOnly? FechaProgramada { get; set; }
    }
}

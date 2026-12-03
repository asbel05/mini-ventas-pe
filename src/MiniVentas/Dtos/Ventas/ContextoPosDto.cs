using MiniVentas.Models;

namespace MiniVentas.Dtos.Ventas
{
    public class ContextoPosDto
    {
        public Tienda? Tienda { get; set; }
        public List<SeriePosDto> Series { get; set; } = [];
        public List<MedioPagoPosDto> MediosPago { get; set; } = [];
        public List<TransportistaPosDto> Transportistas { get; set; } = [];
        public ClientePosDto? ClienteVarios { get; set; }
    }

    public class SeriePosDto
    {
        public int SerieComprobanteId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Serie { get; set; } = string.Empty;
        public int UltimoCorrelativo { get; set; }
    }

    public class MedioPagoPosDto
    {
        public byte MedioPagoId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }

    public class TransportistaPosDto
    {
        public int TransportistaId { get; set; }
        public string Ruc { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
    }
}

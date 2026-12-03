using MiniVentas.Dtos.Ventas;
using MiniVentas.Models;

namespace MiniVentas.ViewModels.Ventas
{
    public class PosViewModel
    {
        public bool PuedeVender { get; set; }
        public string? MotivoBloqueo { get; set; }
        public int? VendedorId { get; set; }
        public string VendedorNombre { get; set; } = string.Empty;
        public Tienda? Tienda { get; set; }
        public List<SeriePosDto> Series { get; set; } = [];
        public List<MedioPagoPosDto> MediosPago { get; set; } = [];
        public List<TransportistaPosDto> Transportistas { get; set; } = [];
        public ClientePosDto? ClienteVarios { get; set; }
        public Guid OperacionIdInicial { get; set; } = Guid.NewGuid();

        public bool TieneSerieBoleta => Series.Any(s => s.Tipo == "BOLETA");
        public bool TieneSerieFactura => Series.Any(s => s.Tipo == "FACTURA");
    }
}

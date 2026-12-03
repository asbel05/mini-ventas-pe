using System.ComponentModel.DataAnnotations;

namespace MiniVentas.Dtos.Ventas
{
    public class RegistrarVentaRequestDto
    {
        [Required(ErrorMessage = "La clave de operación es obligatoria.")]
        public Guid OperacionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un cliente válido.")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Selecciona el tipo de comprobante.")]
        public string TipoComprobante { get; set; } = "BOLETA";

        [Required(ErrorMessage = "Agrega al menos un producto al pedido.")]
        [MinLength(1, ErrorMessage = "Agrega al menos un producto al pedido.")]
        public List<RegistrarVentaDetalleRequestDto> Detalles { get; set; } = [];

        [Required(ErrorMessage = "Registra al menos un medio de pago.")]
        [MinLength(1, ErrorMessage = "Registra al menos un medio de pago.")]
        public List<RegistrarVentaPagoRequestDto> Pagos { get; set; } = [];

        public RegistrarVentaEnvioRequestDto? Envio { get; set; }
    }

    public class RegistrarVentaDetalleRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "El producto seleccionado no es válido.")]
        public int ProductoId { get; set; }

        [Range(typeof(decimal), "0.001", "999999999.999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public decimal Cantidad { get; set; }
    }

    public class RegistrarVentaPagoRequestDto
    {
        [Range(1, byte.MaxValue, ErrorMessage = "El medio de pago seleccionado no es válido.")]
        public byte MedioPagoId { get; set; }

        [Range(typeof(decimal), "0.01", "999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true, ErrorMessage = "El monto de pago debe ser mayor a cero.")]
        public decimal Monto { get; set; }

        [StringLength(100, ErrorMessage = "La referencia no puede superar los 100 caracteres.")]
        public string? Referencia { get; set; }
    }

    public class RegistrarVentaEnvioRequestDto
    {
        [Required(ErrorMessage = "La dirección de entrega es obligatoria.")]
        [StringLength(220, MinimumLength = 5, ErrorMessage = "La dirección de entrega debe tener entre 5 y 220 caracteres.")]
        public string PuntoLlegada { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona la modalidad de envío.")]
        public string Modalidad { get; set; } = "PRIVADO";

        public int? TransportistaId { get; set; }

        public DateOnly? FechaProgramada { get; set; }
    }
}

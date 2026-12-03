using MiniVentas.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniVentas.Dtos.Ventas
{
    public class CrearClienteRapidoDto : IValidatableObject
    {
        [Required(ErrorMessage = "Seleccione el tipo de documento.")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(12, ErrorMessage = "El documento no puede superar los 12 caracteres.")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre o razón social es obligatorio.")]
        [StringLength(160, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 160 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return TipoDocumentoSunat.ValidarDocumento(
                TipoDocumento,
                NumeroDocumento,
                nameof(TipoDocumento),
                nameof(NumeroDocumento));
        }
    }
}

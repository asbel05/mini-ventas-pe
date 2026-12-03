using MiniVentas.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace MiniVentas.ViewModels.Clientes
{
    public class ClienteFormViewModel : IValidatableObject
    {
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de documento.")]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(12, ErrorMessage = "El documento no puede superar los 12 caracteres.")]
        [Display(Name = "Número de Documento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre o razón social es obligatorio.")]
        [StringLength(160, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 160 caracteres.")]
        [Display(Name = "Nombre Completo o Razón Social")]
        public string Nombre { get; set; } = string.Empty;

        public bool EsEdicion => ClienteId > 0;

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

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MiniVentas.ViewModels.Tiendas
{
    public class TiendaFormViewModel : IValidatableObject
    {
        public int TiendaId { get; set; }

        [Required(ErrorMessage = "El código de tienda es obligatorio.")]
        [StringLength(24, MinimumLength = 3, ErrorMessage = "El código debe tener entre 3 y 24 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de la tienda es obligatorio.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 120 caracteres.")]
        [Display(Name = "Nombre de Tienda")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(220, MinimumLength = 5, ErrorMessage = "La dirección debe tener entre 5 y 220 caracteres.")]
        [Display(Name = "Dirección (Punto de partida)")]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres.")]
        [Display(Name = "Teléfono (opcional)")]
        public string? Telefono { get; set; }

        [StringLength(4, ErrorMessage = "La serie debe tener 4 caracteres (ej. B002).")]
        [Display(Name = "Serie de Boleta")]
        public string? SerieBoleta { get; set; }

        [StringLength(4, ErrorMessage = "La serie debe tener 4 caracteres (ej. F002).")]
        [Display(Name = "Serie de Factura")]
        public string? SerieFactura { get; set; }

        public int CorrelativoBoleta { get; set; }
        public int CorrelativoFactura { get; set; }

        [Display(Name = "Tienda activa")]
        public bool Activo { get; set; } = true;

        public bool EsEdicion => TiendaId > 0;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var codigo = Codigo?.Trim() ?? string.Empty;
            if (!Regex.IsMatch(codigo, @"^[A-Za-z0-9-]+$"))
            {
                yield return new ValidationResult(
                    "El código solo puede contener letras, números y guiones (ej. TDA-02).",
                    [nameof(Codigo)]);
            }

            if (!EsEdicion)
            {
                var boleta = SerieBoleta?.Trim().ToUpperInvariant() ?? string.Empty;
                if (!Regex.IsMatch(boleta, @"^B\d{3}$"))
                {
                    yield return new ValidationResult(
                        "La serie de boleta debe tener el formato B001.",
                        [nameof(SerieBoleta)]);
                }

                var factura = SerieFactura?.Trim().ToUpperInvariant() ?? string.Empty;
                if (!Regex.IsMatch(factura, @"^F\d{3}$"))
                {
                    yield return new ValidationResult(
                        "La serie de factura debe tener el formato F001.",
                        [nameof(SerieFactura)]);
                }
            }
        }
    }
}
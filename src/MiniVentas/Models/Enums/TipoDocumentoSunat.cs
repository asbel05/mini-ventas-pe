using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MiniVentas.Models.Enums
{
    public class TipoDocumentoSunat
    {
        public string Codigo { get; }
        public string Abreviatura { get; }
        public string Etiqueta { get; }
        public int LongitudMinima { get; }
        public int LongitudMaxima { get; }
        public bool SoloNumeros { get; }

        private TipoDocumentoSunat(
            string codigo,
            string abreviatura,
            string etiqueta,
            int min,
            int max,
            bool soloNumeros)
        {
            Codigo = codigo;
            Abreviatura = abreviatura;
            Etiqueta = etiqueta;
            LongitudMinima = min;
            LongitudMaxima = max;
            SoloNumeros = soloNumeros;
        }

        public static readonly TipoDocumentoSunat SinDocumento = new("0", "VARIOS", "Sin documento", 1, 12, false);
        public static readonly TipoDocumentoSunat Dni = new("1", "DNI", "DNI (8 dígitos)", 8, 8, true);
        public static readonly TipoDocumentoSunat CarnetExtranjeria = new("4", "CE", "Carnet de Extranjería", 8, 12, false);
        public static readonly TipoDocumentoSunat Ruc = new("6", "RUC", "RUC (11 dígitos)", 11, 11, true);
        public static readonly TipoDocumentoSunat Pasaporte = new("7", "PASAPORTE", "Pasaporte", 8, 12, false);

        public static readonly IReadOnlyList<TipoDocumentoSunat> DisponiblesParaClientes =
        [
            Dni,
            Ruc,
            CarnetExtranjeria,
            Pasaporte
        ];

        public static TipoDocumentoSunat Obtener(string? codigo) => codigo switch
        {
            "0" => SinDocumento,
            "1" => Dni,
            "4" => CarnetExtranjeria,
            "6" => Ruc,
            "7" => Pasaporte,
            _ => new TipoDocumentoSunat(codigo ?? string.Empty, "OTRO", "Otro", 1, 12, false)
        };

        public static IEnumerable<ValidationResult> ValidarDocumento(
            string? codigoTipo,
            string? numeroDocumento,
            string propiedadTipo,
            string propiedadNumero)
        {
            var tipo = codigoTipo?.Trim() ?? string.Empty;
            var doc = numeroDocumento?.Trim() ?? string.Empty;

            if (tipo == Dni.Codigo)
            {
                if (!Regex.IsMatch(doc, @"^\d{8}$"))
                {
                    yield return new ValidationResult(
                        "El DNI debe contener exactamente 8 dígitos numéricos.",
                        [propiedadNumero]);
                }
            }
            else if (tipo == Ruc.Codigo)
            {
                if (!Regex.IsMatch(doc, @"^(10|15|17|20)\d{9}$"))
                {
                    yield return new ValidationResult(
                        "El RUC debe tener 11 dígitos numéricos y empezar con 10, 15, 17 o 20.",
                        [propiedadNumero]);
                }
            }
            else if (tipo == CarnetExtranjeria.Codigo)
            {
                if (!Regex.IsMatch(doc, @"^[A-Za-z0-9]{8,12}$"))
                {
                    yield return new ValidationResult(
                        "El Carnet de Extranjería debe tener entre 8 y 12 caracteres alfanuméricos.",
                        [propiedadNumero]);
                }
            }
            else if (tipo == Pasaporte.Codigo)
            {
                if (!Regex.IsMatch(doc, @"^[A-Za-z0-9]{8,12}$"))
                {
                    yield return new ValidationResult(
                        "El Pasaporte debe tener entre 8 y 12 caracteres alfanuméricos.",
                        [propiedadNumero]);
                }
            }
            else
            {
                yield return new ValidationResult(
                    "El tipo de documento seleccionado no es válido.",
                    [propiedadTipo]);
            }
        }
    }
}

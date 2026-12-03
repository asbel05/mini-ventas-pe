namespace MiniVentas.Models.Enums
{
    public class TipoAfectacionIgvSunat
    {
        public string Codigo { get; }
        public string EtiquetaCorta { get; }
        public string Nombre { get; }
        public bool AplicaIgv { get; }
        public decimal TasaIgv { get; }

        private TipoAfectacionIgvSunat(string codigo, string etiquetaCorta, string nombre, bool aplicaIgv, decimal tasaIgv)
        {
            Codigo = codigo;
            EtiquetaCorta = etiquetaCorta;
            Nombre = nombre;
            AplicaIgv = aplicaIgv;
            TasaIgv = tasaIgv;
        }

        public static readonly TipoAfectacionIgvSunat Gravado = new("10", "IGV 18%", "Gravado — Operación Onerosa (10)", true, 0.18m);
        public static readonly TipoAfectacionIgvSunat Exonerado = new("20", "Exonerado", "Exonerado — Operación Onerosa (20)", false, 0m);
        public static readonly TipoAfectacionIgvSunat Inafecto = new("30", "Inafecto", "Inafecto — Operación Onerosa (30)", false, 0m);

        public static readonly IReadOnlyList<TipoAfectacionIgvSunat> Todos =
        [
            Gravado,
            Exonerado,
            Inafecto
        ];

        public static TipoAfectacionIgvSunat Obtener(string? codigo) => codigo?.Trim() switch
        {
            "10" => Gravado,
            "20" => Exonerado,
            "30" => Inafecto,
            _ => Gravado
        };

        public static bool EsValido(string? codigo)
        {
            var normalizado = codigo?.Trim();
            return !string.IsNullOrEmpty(normalizado) && Todos.Any(t => t.Codigo == normalizado);
        }
    }
}

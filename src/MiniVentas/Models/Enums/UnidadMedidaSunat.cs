namespace MiniVentas.Models.Enums
{
    public class UnidadMedidaSunat
    {
        public string Codigo { get; }
        public string Abreviatura { get; }
        public string Nombre { get; }
        public bool EsServicio { get; }

        private UnidadMedidaSunat(string codigo, string abreviatura, string nombre, bool esServicio = false)
        {
            Codigo = codigo;
            Abreviatura = abreviatura;
            Nombre = nombre;
            EsServicio = esServicio;
        }

        public static readonly UnidadMedidaSunat Unidad = new("NIU", "UND", "Unidad (NIU)");
        public static readonly UnidadMedidaSunat Servicio = new("ZZ", "SRV", "Servicio (ZZ)", true);
        public static readonly UnidadMedidaSunat Paquete = new("PK", "PK", "Paquete (PK)");
        public static readonly UnidadMedidaSunat Caja = new("BX", "CAJA", "Caja (BX)");
        public static readonly UnidadMedidaSunat Kilogramo = new("KGM", "KG", "Kilogramo (KGM)");
        public static readonly UnidadMedidaSunat Litro = new("LTR", "LT", "Litro (LTR)");
        public static readonly UnidadMedidaSunat Metro = new("MTR", "M", "Metro (MTR)");

        public static readonly IReadOnlyList<UnidadMedidaSunat> Todas =
        [
            Unidad,
            Servicio,
            Paquete,
            Caja,
            Kilogramo,
            Litro,
            Metro
        ];

        public static UnidadMedidaSunat Obtener(string? codigo) => codigo?.Trim().ToUpperInvariant() switch
        {
            "NIU" => Unidad,
            "ZZ" => Servicio,
            "PK" => Paquete,
            "BX" => Caja,
            "KGM" => Kilogramo,
            "LTR" => Litro,
            "MTR" => Metro,
            _ => Unidad
        };

        public static bool EsValida(string? codigo)
        {
            var normalizado = codigo?.Trim().ToUpperInvariant();
            return !string.IsNullOrEmpty(normalizado) && Todas.Any(u => u.Codigo == normalizado);
        }
    }
}

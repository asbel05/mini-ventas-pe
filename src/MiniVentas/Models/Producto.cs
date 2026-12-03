using MiniVentas.Models.Enums;

namespace MiniVentas.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioVenta { get; set; }
        public bool Activo { get; set; }

        public int? CategoriaId { get; set; }
        public string? CategoriaCodigo { get; set; }
        public string? CategoriaNombre { get; set; }
        public string? CodigoBarras { get; set; }
        public string? Marca { get; set; }
        public string UnidadMedida { get; set; } = UnidadMedidaSunat.Unidad.Codigo;
        public string TipoAfectacionIgv { get; set; } = TipoAfectacionIgvSunat.Gravado.Codigo;
        public decimal? PrecioCosto { get; set; }
        public bool ControlaStock { get; set; } = true;

        public string UnidadAbreviatura => UnidadMedidaSunat.Obtener(UnidadMedida).Abreviatura;
        public string AfectacionEtiqueta => TipoAfectacionIgvSunat.Obtener(TipoAfectacionIgv).EtiquetaCorta;
        public bool EsServicio => UnidadMedidaSunat.Obtener(UnidadMedida).EsServicio;

        public decimal ValorVentaSinIgv => TipoAfectacionIgvSunat.Obtener(TipoAfectacionIgv).AplicaIgv
            ? Math.Round(PrecioVenta / 1.18m, 2, MidpointRounding.AwayFromZero)
            : PrecioVenta;

        public decimal MontoIgv => PrecioVenta - ValorVentaSinIgv;

        public decimal? MargenPorcentaje => PrecioCosto.HasValue && PrecioVenta > 0
            ? Math.Round(((PrecioVenta - PrecioCosto.Value) / PrecioVenta) * 100m, 1, MidpointRounding.AwayFromZero)
            : null;
    }
}

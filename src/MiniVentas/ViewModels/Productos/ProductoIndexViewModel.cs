using MiniVentas.Models;

namespace MiniVentas.ViewModels.Productos
{
    public class ProductoIndexViewModel
    {
        public string? Busqueda { get; set; }
        public bool? SoloActivos { get; set; }
        public int? CategoriaId { get; set; }
        public string? TipoAfectacionIgv { get; set; }

        public List<Categoria> Categorias { get; set; } = [];
        public List<Producto> Productos { get; set; } = [];

        public bool TieneFiltrosActivos =>
            !string.IsNullOrWhiteSpace(Busqueda)
            || SoloActivos.HasValue
            || CategoriaId.HasValue
            || !string.IsNullOrWhiteSpace(TipoAfectacionIgv);

        public int TotalProductos => Productos.Count;
        public int TotalActivos => Productos.Count(p => p.Activo);
        public int TotalServicios => Productos.Count(p => p.EsServicio);
        public int TotalExoneradosInafectos => Productos.Count(p => p.TipoAfectacionIgv != "10");

        public decimal? MargenPromedio
        {
            get
            {
                var margenes = Productos
                    .Where(p => p.MargenPorcentaje.HasValue)
                    .Select(p => p.MargenPorcentaje!.Value)
                    .ToList();

                return margenes.Count == 0
                    ? null
                    : Math.Round(margenes.Average(), 1, MidpointRounding.AwayFromZero);
            }
        }
    }
}

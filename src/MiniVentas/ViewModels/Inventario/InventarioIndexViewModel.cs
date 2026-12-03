using MiniVentas.Dtos.Inventario;
using MiniVentas.Models;

namespace MiniVentas.ViewModels.Inventario
{
    public class InventarioIndexViewModel
    {
        public int? TiendaId { get; set; }
        public string? Busqueda { get; set; }
        public int? CategoriaId { get; set; }
        public string? EstadoStock { get; set; }

        public bool EsAdmin { get; set; }
        public Tienda? TiendaSeleccionada { get; set; }
        public List<Tienda> Tiendas { get; set; } = [];
        public List<Categoria> Categorias { get; set; } = [];
        public List<TipoMovimientoStockDto> TiposMovimientoManuales { get; set; } = [];
        public List<StockTiendaDto> Items { get; set; } = [];

        public bool TieneFiltrosActivos =>
            !string.IsNullOrWhiteSpace(Busqueda)
            || CategoriaId.HasValue
            || !string.IsNullOrWhiteSpace(EstadoStock);

        public int TotalItems => Items.Count;
        public int TotalAgotados => Items.Count(i => i.EstadoStockCodigo == "AGOTADO");
        public int TotalBajoMinimo => Items.Count(i => i.EstadoStockCodigo == "BAJO");
    }
}

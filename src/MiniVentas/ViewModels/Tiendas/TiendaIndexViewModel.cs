using MiniVentas.Models;

namespace MiniVentas.ViewModels.Tiendas
{
    public class TiendaIndexViewModel
    {
        public string? Busqueda { get; set; }
        public bool? SoloActivos { get; set; }
        public List<Tienda> Tiendas { get; set; } = new();
    }
}

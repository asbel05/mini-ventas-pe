namespace MiniVentas.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public int TotalProductos { get; set; }
    }
}

using MiniVentas.Dtos.Ventas;
using MiniVentas.Models;
using MiniVentas.Models.Enums;

namespace MiniVentas.ViewModels.Ventas
{
    public class TicketViewModel
    {
        public VentaRegistradaDto Venta { get; set; } = new();

        public string NumeroPedido => $"PED-{Venta.PedidoId:D6}";

        public string TipoComprobanteTitulo => Venta.TipoComprobante == "FACTURA"
            ? "FACTURA ELECTRÓNICA"
            : "BOLETA DE VENTA ELECTRÓNICA";

        public string ReceptorDocumentoEtiqueta => TipoDocumentoSunat.Obtener(Venta.ReceptorTipoDoc).Abreviatura;

        public DateTime FechaHoraPeru => ZonaHorariaPeru.ConvertirDesdeUtc(Venta.RegistradoEnUtc);
    }
}

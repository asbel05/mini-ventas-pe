using MiniVentas.Dtos.Ventas;
using MiniVentas.Models.Enums;

namespace MiniVentas.ViewModels.Ventas
{
    public class TicketViewModel
    {
        public VentaRegistradaDto Venta { get; set; } = new();

        public string TipoComprobanteTitulo => Venta.TipoComprobante == "FACTURA"
            ? "FACTURA ELECTRÓNICA"
            : "BOLETA DE VENTA ELECTRÓNICA";

        public string ReceptorDocumentoEtiqueta => TipoDocumentoSunat.Obtener(Venta.ReceptorTipoDoc).Abreviatura;

        public DateTime FechaHoraPeru => ConvertirHoraPeru(Venta.RegistradoEnUtc);

        private static DateTime ConvertirHoraPeru(DateTime utc)
        {
            var fechaUtc = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
            try
            {
                var zona = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(fechaUtc, zona);
            }
            catch (TimeZoneNotFoundException)
            {
                return fechaUtc.AddHours(-5);
            }
        }
    }
}

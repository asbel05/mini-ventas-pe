using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MiniVentas.ViewModels.Shared
{
    public class NotificacionViewModel
    {
        private const string ClaveExito = "Notificacion.Exito";
        private const string ClaveAviso = "Notificacion.Aviso";

        public string? MensajeExito { get; init; }
        public string? MensajeAviso { get; init; }

        public static void GuardarExito(ITempDataDictionary tempData, string mensaje)
        {
            tempData[ClaveExito] = mensaje;
        }

        public static void GuardarAviso(ITempDataDictionary tempData, string mensaje)
        {
            tempData[ClaveAviso] = mensaje;
        }

        public static NotificacionViewModel Leer(ITempDataDictionary tempData) => new()
        {
            MensajeExito = tempData[ClaveExito] as string,
            MensajeAviso = tempData[ClaveAviso] as string
        };
    }
}

using Microsoft.AspNetCore.Mvc;
using MiniVentas.ViewModels.Shared;

namespace MiniVentas.Controllers
{
    public abstract class ControladorBase : Controller
    {
        protected void NotificarExito(string mensaje)
        {
            NotificacionViewModel.GuardarExito(TempData, mensaje);
        }

        protected void NotificarAviso(string mensaje)
        {
            NotificacionViewModel.GuardarAviso(TempData, mensaje);
        }

        protected string ObtenerPrimerErrorModelo()
        {
            return ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                ?? "Revisa los datos ingresados.";
        }
    }
}

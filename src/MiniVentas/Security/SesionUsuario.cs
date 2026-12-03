using Microsoft.AspNetCore.Authentication.Cookies;
using MiniVentas.Models;
using System.Security.Claims;

namespace MiniVentas.Security
{
    public static class SesionUsuario
    {
        public const string ClaimNombreCompleto = "NombreCompleto";
        public const string ClaimVendedorId = "VendedorId";
        public const string ClaimTiendaId = "TiendaId";
        public const string ClaimTiendaCodigo = "TiendaCodigo";
        public const string ClaimTiendaNombre = "TiendaNombre";
        public const string ClaimTiendaDireccion = "TiendaDireccion";
        public const string ClaimTiendaActiva = "TiendaActiva";

        public static ClaimsPrincipal CrearPrincipal(Usuario usuario)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
                new(ClaimTypes.Name, usuario.NombreUsuario),
                new(ClaimNombreCompleto, usuario.Nombre),
                new(ClaimTypes.Role, usuario.RolCodigo)
            };

            if (usuario.VendedorId.HasValue)
            {
                claims.Add(new Claim(ClaimVendedorId, usuario.VendedorId.Value.ToString()));
            }

            if (usuario.TiendaId.HasValue)
            {
                claims.Add(new Claim(ClaimTiendaId, usuario.TiendaId.Value.ToString()));
                if (!string.IsNullOrWhiteSpace(usuario.TiendaCodigo))
                    claims.Add(new Claim(ClaimTiendaCodigo, usuario.TiendaCodigo));
                if (!string.IsNullOrWhiteSpace(usuario.TiendaNombre))
                    claims.Add(new Claim(ClaimTiendaNombre, usuario.TiendaNombre));
                if (!string.IsNullOrWhiteSpace(usuario.TiendaDireccion))
                    claims.Add(new Claim(ClaimTiendaDireccion, usuario.TiendaDireccion));
                if (usuario.TiendaActiva.HasValue)
                    claims.Add(new Claim(ClaimTiendaActiva, usuario.TiendaActiva.Value.ToString()));
            }

            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identidad);
        }

        public static int? ObtenerUsuarioId(ClaimsPrincipal? user)
        {
            return int.TryParse(user?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
        }

        public static string ObtenerNombreCompleto(ClaimsPrincipal? user)
        {
            return user?.FindFirstValue(ClaimNombreCompleto)
                ?? user?.Identity?.Name
                ?? string.Empty;
        }

        public static int? ObtenerVendedorId(ClaimsPrincipal? user)
        {
            return int.TryParse(user?.FindFirstValue(ClaimVendedorId), out var id) ? id : null;
        }

        public static int? ObtenerTiendaId(ClaimsPrincipal? user)
        {
            return int.TryParse(user?.FindFirstValue(ClaimTiendaId), out var id) ? id : null;
        }

        public static string? ObtenerTiendaEtiqueta(ClaimsPrincipal? user)
        {
            var codigo = user?.FindFirstValue(ClaimTiendaCodigo);
            var nombre = user?.FindFirstValue(ClaimTiendaNombre);
            if (string.IsNullOrWhiteSpace(codigo) && string.IsNullOrWhiteSpace(nombre))
                return null;
            return string.IsNullOrWhiteSpace(codigo) ? nombre : $"{codigo} · {nombre}";
        }

        public static bool TieneTiendaActiva(ClaimsPrincipal? user)
        {
            return bool.TryParse(user?.FindFirstValue(ClaimTiendaActiva), out var activa) && activa;
        }
    }
}

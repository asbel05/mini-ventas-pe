namespace MiniVentas.Models
{
    public static class ZonaHorariaPeru
    {
        public static DateTime ConvertirDesdeUtc(DateTime utc)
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

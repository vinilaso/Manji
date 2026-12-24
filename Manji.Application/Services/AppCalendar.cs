namespace Manji.Application.Services
{
    /// <summary>
    /// Calendário do aplicativo: o dia vira à meia-noite no fuso de São Paulo.
    /// </summary>
    internal static class AppCalendar
    {
        private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        internal static DateOnly Today(TimeProvider timeProvider)
        {
            ArgumentNullException.ThrowIfNull(timeProvider);

            DateTimeOffset local = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), TimeZone);
            return DateOnly.FromDateTime(local.DateTime);
        }
    }
}

namespace Manji.Domain.Date
{
    public static class AppCalendar
    {
        private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

        public static DateOnly Today(TimeProvider timeProvider)
        {
            ArgumentNullException.ThrowIfNull(timeProvider);

            DateTimeOffset local = TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), TimeZone);
            return DateOnly.FromDateTime(local.DateTime);
        }

        public static DateTimeOffset StartOfDay(DateOnly date)
        {
            DateTime localMidnight = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            return new DateTimeOffset(localMidnight, TimeZone.GetUtcOffset(localMidnight));
        }
    }
}

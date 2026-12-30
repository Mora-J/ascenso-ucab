using Ascenso.Domain.Common;

namespace Ascenso.Infrastructure.Adapters.Time;

public sealed class SystemClock : IClock
{
    private static readonly TimeZoneInfo CaracasTimeZone = ResolveCaracasTimeZone();

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    public DateTimeOffset NowCaracas => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, CaracasTimeZone);

    private static TimeZoneInfo ResolveCaracasTimeZone()
    {
        foreach (var id in new[] { "America/Caracas", "Venezuela Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        return TimeZoneInfo.CreateCustomTimeZone(
            "America/Caracas",
            TimeSpan.FromHours(-4),
            "Venezuela Time (UTC-4)",
            "Venezuela Standard Time");
    }
}

using Ascenso.Domain.Common;

namespace Ascenso.Domain.Tests.Fakes;

/// <summary>
/// Reloj determinista de prueba para CP-U-01..53 (sin dependencia a reloj de sistema).
/// </summary>
public sealed class FakeClock : IClock
{
    private static readonly TimeSpan CaracasOffset = TimeSpan.FromHours(-4);

    public DateTimeOffset UtcNow { get; private set; }

    public DateTimeOffset NowCaracas => UtcNow.ToOffset(CaracasOffset);

    public FakeClock(DateTimeOffset initialUtcNow)
    {
        UtcNow = initialUtcNow.ToUniversalTime();
    }

    public void SetUtcNow(DateTimeOffset utcNow)
    {
        UtcNow = utcNow.ToUniversalTime();
    }

    public void Advance(TimeSpan delta)
    {
        UtcNow = UtcNow.Add(delta);
    }
}

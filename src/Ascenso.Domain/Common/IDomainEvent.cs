namespace Ascenso.Domain.Common;

public interface IDomainEvent
{
    DateTimeOffset OcurridoEnUtc { get; }
}

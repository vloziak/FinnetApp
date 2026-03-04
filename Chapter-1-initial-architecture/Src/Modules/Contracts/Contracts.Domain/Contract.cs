namespace EvolutionaryArchitecture.Fitnet.Contracts.Domain;

public sealed class Contract
{
    private static TimeSpan StandardDuration => TimeSpan.FromDays(365);

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTimeOffset PreparedAt { get; private set; }
    public TimeSpan Duration { get; private set; }
    public DateTimeOffset? SignedAt { get; private set; }
    public DateTimeOffset? ExpiringAt { get; private set; }
    public bool IsSigned => SignedAt.HasValue;

    private Contract() { } // EF Core

    private Contract(Guid id, Guid customerId, DateTimeOffset preparedAt, TimeSpan duration)
    {
        Id = id;
        CustomerId = customerId;
        PreparedAt = preparedAt;
        Duration = duration;
    }

    public static Contract Prepare(Guid customerId, DateTimeOffset preparedAt)
    {
        return new Contract(
            Guid.NewGuid(),
            customerId,
            preparedAt,
            StandardDuration);
    }

    public void Sign(DateTimeOffset signedAt, DateTimeOffset dateNow)
    {
        SignedAt = signedAt;
        ExpiringAt = dateNow.Add(Duration);
    }
}

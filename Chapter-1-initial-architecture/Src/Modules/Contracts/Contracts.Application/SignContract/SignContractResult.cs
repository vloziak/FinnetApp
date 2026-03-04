namespace EvolutionaryArchitecture.Fitnet.Contracts.Application.SignContract;

public sealed record SignContractResult(Guid ContractId, Guid CustomerId, DateTimeOffset SignedAt, DateTimeOffset ExpireAt);

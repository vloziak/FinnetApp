namespace EvolutionaryArchitecture.Fitnet.Contracts.Application;

using PrepareContract;
using SignContract;

public interface IContractService
{
    Task<Guid> PrepareAsync(PrepareContractRequest request, CancellationToken cancellationToken = default);
    Task<SignContractResult?> SignAsync(Guid contractId, SignContractRequest request, CancellationToken cancellationToken = default);
}

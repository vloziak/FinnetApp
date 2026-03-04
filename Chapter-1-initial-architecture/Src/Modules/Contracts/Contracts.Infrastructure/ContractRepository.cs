namespace EvolutionaryArchitecture.Fitnet.Contracts.Infrastructure;

using Application;
using Domain;
using Microsoft.EntityFrameworkCore;

internal sealed class ContractRepository(ContractsPersistence persistence) : IContractRepository
{
    public Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        persistence.Contracts.FindAsync([id], cancellationToken).AsTask();

    public async Task<Contract?> GetLastSignedContractForCustomerAsync(Guid customerId, CancellationToken cancellationToken = default) =>
        await persistence.Contracts
            .OrderByDescending(c => c.PreparedAt)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId, cancellationToken);

    public async Task AddAsync(Contract contract, CancellationToken cancellationToken = default) =>
        await persistence.Contracts.AddAsync(contract, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        persistence.SaveChangesAsync(cancellationToken);
}

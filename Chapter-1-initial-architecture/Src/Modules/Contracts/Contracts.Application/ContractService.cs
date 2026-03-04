namespace EvolutionaryArchitecture.Fitnet.Contracts.Application;

using Domain;
using PrepareContract;
using PrepareContract.BusinessRules;
using SignContract;
using SignContract.BusinessRules;

internal sealed class ContractService(IContractRepository repository, TimeProvider timeProvider) : IContractService
{
    public async Task<Guid> PrepareAsync(PrepareContractRequest request, CancellationToken cancellationToken = default)
    {
        new ContractCanBePreparedOnlyForAdultRule(request.CustomerAge).Validate();
        new CustomerMustBeSmallerThanMaximumHeightLimitRule(request.CustomerHeight).Validate();

        var previousContract = await repository.GetLastSignedContractForCustomerAsync(request.CustomerId, cancellationToken);
        new PreviousContractHasToBeSignedRule(previousContract?.IsSigned).Validate();

        var contract = Contract.Prepare(request.CustomerId, request.PreparedAt);
        await repository.AddAsync(contract, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return contract.Id;
    }

    public async Task<SignContractResult?> SignAsync(Guid contractId, SignContractRequest request, CancellationToken cancellationToken = default)
    {
        var contract = await repository.GetByIdAsync(contractId, cancellationToken);
        if (contract is null)
        {
            return null;
        }

        var dateNow = timeProvider.GetUtcNow();
        new ContractCanOnlyBeSignedWithin30DaysFromPreparation(contract.PreparedAt, request.SignedAt).Validate();

        contract.Sign(request.SignedAt, dateNow);
        await repository.SaveChangesAsync(cancellationToken);

        return new SignContractResult(
            contract.Id,
            contract.CustomerId,
            contract.SignedAt!.Value,
            contract.ExpiringAt!.Value);
    }
}

namespace EvolutionaryArchitecture.Fitnet.Contracts.Application.SignContract.BusinessRules;

internal sealed class ContractCanOnlyBeSignedWithin30DaysFromPreparation(DateTimeOffset preparedAt, DateTimeOffset signedAt)
{
    public void Validate()
    {
        var timeDifference = signedAt.Date - preparedAt.Date;
        if (timeDifference > TimeSpan.FromDays(30))
        {
            throw new ContractRuleValidationException(
                "Contract can not be signed because more than 30 days have passed from the contract preparation");
        }
    }
}

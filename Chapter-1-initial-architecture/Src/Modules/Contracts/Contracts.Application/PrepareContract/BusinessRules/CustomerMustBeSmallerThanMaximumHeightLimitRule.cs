namespace EvolutionaryArchitecture.Fitnet.Contracts.Application.PrepareContract.BusinessRules;

internal sealed class CustomerMustBeSmallerThanMaximumHeightLimitRule(int height)
{
    private const int MaximumHeight = 210;

    public void Validate()
    {
        if (height > MaximumHeight)
        {
            throw new ContractRuleValidationException("Customer height must fit maximum limit for gym instruments");
        }
    }
}

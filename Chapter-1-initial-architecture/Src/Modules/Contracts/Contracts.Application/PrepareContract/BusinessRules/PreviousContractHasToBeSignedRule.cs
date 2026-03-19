namespace EvolutionaryArchitecture.Fitnet.Contracts.Application.PrepareContract.BusinessRules;

internal sealed class PreviousContractHasToBeSignedRule(bool? signed)
{
    public void Validate()
    {
        if (signed is false)
        {
            throw new ContractRuleValidationException("Previous contract must be signed by the customer");
        }
    }
}

namespace EvolutionaryArchitecture.Fitnet.Contracts.Application.PrepareContract.BusinessRules;

internal sealed class ContractCanBePreparedOnlyForAdultRule(int age)
{
    public void Validate()
    {
        if (age < 18)
        {
            throw new ContractRuleValidationException("Contract can not be prepared for a person who is not adult");
        }
    }
}

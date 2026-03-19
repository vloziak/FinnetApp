namespace EvolutionaryArchitecture.Fitnet.UnitTests.Contracts.PrepareContract.BusinessRules;

using EvolutionaryArchitecture.Fitnet.Contracts.Application;
using EvolutionaryArchitecture.Fitnet.Contracts.Application.PrepareContract.BusinessRules;

public sealed class ContractCanBePreparedOnlyForAdultRuleTests
{
    [Fact]
    internal void Given_customer_age_which_is_less_than_18_Then_validation_should_throw()
    {
        var rule = new ContractCanBePreparedOnlyForAdultRule(17);
        var exception = Should.Throw<ContractRuleValidationException>(rule.Validate);
        exception.Message.ShouldBe("Contract can not be prepared for a person who is not adult");
    }

    [Fact]
    internal void Given_customer_age_which_is_equal_to_18_Then_validation_should_pass() =>
        Should.NotThrow(() => new ContractCanBePreparedOnlyForAdultRule(18).Validate());

    [Fact]
    internal void Given_customer_age_which_is_greater_than_18_Then_validation_should_pass() =>
        Should.NotThrow(() => new ContractCanBePreparedOnlyForAdultRule(19).Validate());
}

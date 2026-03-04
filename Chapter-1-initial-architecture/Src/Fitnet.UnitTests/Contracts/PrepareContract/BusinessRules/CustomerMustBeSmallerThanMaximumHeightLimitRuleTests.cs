namespace EvolutionaryArchitecture.Fitnet.UnitTests.Contracts.PrepareContract.BusinessRules;

using EvolutionaryArchitecture.Fitnet.Contracts.Application;
using EvolutionaryArchitecture.Fitnet.Contracts.Application.PrepareContract.BusinessRules;

public sealed class CustomerMustBeSmallerThanMaximumHeightLimitRuleTests
{
    [Fact]
    internal void Given_customer_height_which_is_greater_than_maximum_height_limit_Then_validation_should_throw()
    {
        const int height = 211;
        var rule = new CustomerMustBeSmallerThanMaximumHeightLimitRule(height);
        var exception = Should.Throw<ContractRuleValidationException>(rule.Validate);
        exception.Message.ShouldBe("Customer height must fit maximum limit for gym instruments");
    }

    [Fact]
    internal void Given_customer_height_which_is_equal_to_maximum_height_limit_Then_validation_should_pass() =>
        Should.NotThrow(() => new CustomerMustBeSmallerThanMaximumHeightLimitRule(210).Validate());

    [Fact]
    internal void Given_customer_height_which_is_less_than_maximum_height_limit_Then_validation_should_pass() =>
        Should.NotThrow(() => new CustomerMustBeSmallerThanMaximumHeightLimitRule(209).Validate());
}

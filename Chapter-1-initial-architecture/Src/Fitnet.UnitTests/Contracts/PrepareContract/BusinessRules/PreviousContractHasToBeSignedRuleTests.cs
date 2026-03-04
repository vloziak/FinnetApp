namespace EvolutionaryArchitecture.Fitnet.UnitTests.Contracts.PrepareContract.BusinessRules;

using EvolutionaryArchitecture.Fitnet.Contracts.Application;
using EvolutionaryArchitecture.Fitnet.Contracts.Application.PrepareContract.BusinessRules;

public sealed class PreviousContractHasToBeSignedRuleTests
{
    [Fact]
    internal void Given_previous_contract_signed_Then_validation_should_pass() =>
        Should.NotThrow(() => new PreviousContractHasToBeSignedRule(true).Validate());

    [Fact]
    internal void Given_previous_contract_not_exists_Then_validation_should_pass() =>
        Should.NotThrow(() => new PreviousContractHasToBeSignedRule(null).Validate());

    [Fact]
    internal void Given_previous_contract_unsigned_Then_validation_should_throw()
    {
        var exception = Should.Throw<ContractRuleValidationException>(() => new PreviousContractHasToBeSignedRule(false).Validate());
        exception.Message.ShouldBe("Previous contract must be signed by the customer");
    }
}

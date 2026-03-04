namespace EvolutionaryArchitecture.Fitnet.UnitTests.Contracts.SignContract.BusinessRules;

using EvolutionaryArchitecture.Fitnet.Contracts.Application;
using EvolutionaryArchitecture.Fitnet.Contracts.Application.SignContract.BusinessRules;

public sealed class ContractCanOnlyBeSignedWithin30DaysFromPreparationTests
{
    [Fact]
    internal void Given_signed_at_date_which_is_more_than_30_days_from_prepared_at_date_Then_validation_should_throw()
    {
        var preparedAt = DateTimeOffset.Now;
        var signedAt = DateTimeOffset.Now.AddDays(31);
        var rule = new ContractCanOnlyBeSignedWithin30DaysFromPreparation(preparedAt, signedAt);
        var exception = Should.Throw<ContractRuleValidationException>(rule.Validate);
        exception.Message.ShouldBe("Contract can not be signed because more than 30 days have passed from the contract preparation");
    }

    [Fact]
    internal void Given_signed_at_date_which_is_30_days_from_prepared_at_date_Then_validation_should_pass()
    {
        var preparedAt = DateTimeOffset.Now;
        var signedAt = DateTimeOffset.Now.AddDays(30);
        Should.NotThrow(() => new ContractCanOnlyBeSignedWithin30DaysFromPreparation(preparedAt, signedAt).Validate());
    }

    [Fact]
    internal void Given_signed_at_date_which_is_less_than_30_days_from_prepared_at_date_Then_validation_should_pass()
    {
        var preparedAt = DateTimeOffset.Now;
        var signedAt = DateTimeOffset.Now.AddDays(29);
        Should.NotThrow(() => new ContractCanOnlyBeSignedWithin30DaysFromPreparation(preparedAt, signedAt).Validate());
    }
}

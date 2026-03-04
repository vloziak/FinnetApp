namespace EvolutionaryArchitecture.Fitnet.Contracts.Application.SignContract;

using FluentValidation;

internal sealed class SignContractRequestValidator : AbstractValidator<SignContractRequest>
{
    public SignContractRequestValidator() =>
        RuleFor(r => r.SignedAt).NotEmpty();
}

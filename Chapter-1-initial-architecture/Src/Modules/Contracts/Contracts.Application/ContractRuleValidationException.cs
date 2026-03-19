namespace EvolutionaryArchitecture.Fitnet.Contracts.Application;

public sealed class ContractRuleValidationException(string message) : InvalidOperationException(message);

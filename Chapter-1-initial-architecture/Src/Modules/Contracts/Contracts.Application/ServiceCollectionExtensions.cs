namespace EvolutionaryArchitecture.Fitnet.Contracts.Application;

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddContractsApplication(this IServiceCollection services)
    {
        services.AddScoped<IContractService, ContractService>();
        services.AddValidatorsFromAssemblyContaining<IContractService>(includeInternalTypes: true);
        return services;
    }
}

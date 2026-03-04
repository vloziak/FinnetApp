namespace EvolutionaryArchitecture.Fitnet.Contracts.Infrastructure;

using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

internal static class AutomaticMigrationsExtensions
{
    internal static IApplicationBuilder UseContractsMigrations(this IApplicationBuilder applicationBuilder)
    {
        using var scope = applicationBuilder.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ContractsPersistence>();
        context.Database.Migrate();
        return applicationBuilder;
    }
}

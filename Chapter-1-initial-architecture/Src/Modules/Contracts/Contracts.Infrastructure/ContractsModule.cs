namespace EvolutionaryArchitecture.Fitnet.Contracts.Infrastructure;

using Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;

public static class ContractsModule
{
    public static IServiceCollection AddContracts(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddContractsApplication();

        services.Configure<ContractsPersistenceOptions>(
            configuration.GetSection(ContractsPersistenceOptions.SectionName));
        services.AddOptionsWithValidateOnStart<ContractsPersistenceOptions>();
        services.AddDbContext<ContractsPersistence>((sp, options) =>
        {
            var opts = sp.GetRequiredService<IOptions<ContractsPersistenceOptions>>();
            options.UseNpgsql(opts.Value.Contracts);
        });
        services.AddScoped<IContractRepository, ContractRepository>();

        return services;
    }

    public static IApplicationBuilder UseContracts(this IApplicationBuilder app)
    {
        app.UseContractsMigrations();
        return app;
    }
}

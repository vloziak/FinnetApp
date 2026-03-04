namespace EvolutionaryArchitecture.Fitnet.Contracts;

using Application;
using Application.PrepareContract;
using Application.SignContract;
using Common.Events.EventBus;
using Common.Validation.Requests;
using SignContract.Events;

internal static class ContractsEndpoints
{
    internal static void MapContracts(this IEndpointRouteBuilder app)
    {
        app.MapPost(ContractsApiPaths.Prepare,
                async (PrepareContractRequest request,
                    IContractService contractService,
                    CancellationToken cancellationToken) =>
                {
                    var contractId = await contractService.PrepareAsync(request, cancellationToken);
                    return Results.Created($"/{ContractsApiPaths.Prepare}/{contractId}", contractId);
                })
            .ValidateRequest<PrepareContractRequest>()
            .WithSummary("Triggers preparation of a new contract for new or existing customer")
            .WithDescription("This endpoint is used to prepare a new contract for new and existing customers.")
            .Produces<string>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status500InternalServerError);

        app.MapPatch(ContractsApiPaths.Sign,
                async (Guid id, SignContractRequest request,
                    IContractService contractService,
                    IEventBus eventBus,
                    TimeProvider timeProvider,
                    CancellationToken cancellationToken) =>
                {
                    var result = await contractService.SignAsync(id, request, cancellationToken);
                    if (result is null)
                    {
                        return Results.NotFound();
                    }

                    var @event = ContractSignedEvent.Create(
                        result.ContractId,
                        result.CustomerId,
                        result.SignedAt,
                        result.ExpireAt,
                        timeProvider.GetUtcNow());
                    await eventBus.PublishAsync(@event, cancellationToken);

                    return Results.NoContent();
                })
            .ValidateRequest<SignContractRequest>()
            .WithSummary("Signs prepared contract")
            .WithDescription("This endpoint is used to sign prepared contract by customer.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status500InternalServerError);
    }
}

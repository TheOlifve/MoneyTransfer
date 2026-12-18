using TransferService.API.Contracts;
using TransferService.Application.Interfaces;
using TransferService.Domain.Entities;
using TransferService.Domain.Enums;

namespace TransferService.API.Endpoints;

public static class TransferEndpoints
{
    public static void MapTransferEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transfers")
            .WithTags("Transfers");

        group.MapPost("/", async (
            CreateTransferRequest request,
            ITransferService service) =>
        {
            var transfer = new TransferEntity
            {
                Id = Guid.NewGuid(),
                Sender = request.Sender,
                Receiver= request.Receiver,
                Amount = request.Amount,
                Status = TransferStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await service.CreateAsync(transfer);

            return Results.Created(
                $"/api/transfers/{transfer.Id}",
                transfer);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            ITransferService service) =>
        {
            var transfer = await service.GetByIdAsync(id);

            return transfer is null
                ? Results.NotFound()
                : Results.Ok(transfer);
        });

        group.MapGet("/", async (
            ITransferService service) =>
        {
            var transfers = await service.GetAllAsync();

            return Results.Ok(transfers);
        });
    }
}
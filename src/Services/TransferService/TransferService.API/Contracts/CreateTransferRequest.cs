namespace TransferService.API.Contracts;

public record CreateTransferRequest(
    string Sender,
    string Receiver,
    decimal Amount);
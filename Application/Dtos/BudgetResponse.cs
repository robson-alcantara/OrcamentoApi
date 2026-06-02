namespace OrcamentoApi.Application.Dtos;

public sealed record BudgetResponse(
    Guid Id,
    int ClientId,
    int VehicleId,
    List<BudgetItemResponse> Items,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt
);

namespace OrcamentoApi.Application.Dtos;

public sealed record BudgetItemRequest(
    Guid? Id,
    string Description,
    int Quantity,
    decimal UnitPrice
);

namespace OrcamentoApi.Application.Dtos;

public sealed record BudgetItemResponse(
    string Description,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount,
    Guid Id
);

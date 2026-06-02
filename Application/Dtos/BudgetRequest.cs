namespace OrcamentoApi.Application.Dtos;

public sealed record BudgetRequest(
    int? ClientId,
    int? VehicleId,
    List<BudgetItemRequest> Items
);

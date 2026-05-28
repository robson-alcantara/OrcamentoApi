namespace OrcamentoApi.Application.Dtos;

public sealed record OrcamentoItemResponse(
    string Descricao,
    int Quantidade,
    decimal ValorUnitario,
    decimal ValorTotal,
    Guid Id
);

namespace OrcamentoApi.Application.Dtos;

public sealed record OrcamentoItemRequest(
    Guid? Id,
    string Descricao,
    int Quantidade,
    decimal ValorUnitario
);

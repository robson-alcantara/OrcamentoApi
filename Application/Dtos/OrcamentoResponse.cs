namespace OrcamentoApi.Application.Dtos;

public sealed record OrcamentoResponse(
    Guid Id,
    int ClienteId,
    int VeiculoId,
    List<OrcamentoItemResponse> Itens,
    decimal ValorTotal,
    string Status,
    DateTime DataCriacao
);

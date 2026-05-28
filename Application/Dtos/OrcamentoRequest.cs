namespace OrcamentoApi.Application.Dtos;

public sealed record OrcamentoRequest(
    int? ClienteId,
    int? VeiculoId,
    List<OrcamentoItemRequest> Itens
);

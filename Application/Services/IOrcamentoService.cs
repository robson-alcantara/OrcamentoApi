using OrcamentoApi.Application.Dtos;

namespace OrcamentoApi.Application.Services;

public interface IOrcamentoService
{
    Task<OrcamentoResponse> CriarAsync(OrcamentoRequest request, CancellationToken cancellationToken);
    Task<OrcamentoResponse?> AtualizarAsync(Guid id, OrcamentoRequest request, CancellationToken cancellationToken);
    Task<List<OrcamentoResponse>> ListarAsync(CancellationToken cancellationToken);
    Task<OrcamentoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> RemoverAsync(Guid id, CancellationToken cancellationToken);
}

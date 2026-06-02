using OrcamentoApi.Application.Dtos;

namespace OrcamentoApi.Application.Services;

public interface IBudgetService
{
    Task<BudgetResponse> CreateAsync(BudgetRequest request, CancellationToken cancellationToken);
    Task<BudgetResponse?> UpdateAsync(Guid id, BudgetRequest request, CancellationToken cancellationToken);
    Task<List<BudgetResponse>> ListAsync(CancellationToken cancellationToken);
    Task<BudgetResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken);
}

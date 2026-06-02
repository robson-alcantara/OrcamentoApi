using Microsoft.EntityFrameworkCore;
using OrcamentoApi.Application.Dtos;
using OrcamentoApi.Domain.Entities;
using OrcamentoApi.Infrastructure.Persistence;

namespace OrcamentoApi.Application.Services;

public sealed class BudgetService(AppDbContext dbContext) : IBudgetService
{
    public async Task<BudgetResponse> CreateAsync(BudgetRequest request, CancellationToken cancellationToken)
    {
        var items = request.Items.Select(i => new BudgetItem(
            i.Id ?? Guid.NewGuid(),
            i.Description.Trim(),
            i.Quantity,
            i.UnitPrice
        )).ToList();

        var totalAmount = items.Sum(i => i.TotalAmount);
        var budget = new Budget(
            request.ClientId!.Value,
            request.VehicleId!.Value,
            items,
            totalAmount
        );

        dbContext.Budgets.Add(budget);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(budget);
    }

    public async Task<BudgetResponse?> UpdateAsync(Guid id, BudgetRequest request, CancellationToken cancellationToken)
    {
        var budget = await dbContext.Budgets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (budget is null)
        {
            return null;
        }

        if (request.ClientId.HasValue)
        {
            budget.UpdateClientId(request.ClientId.Value);
        }

        if (request.VehicleId.HasValue)
        {
            budget.UpdateVehicleId(request.VehicleId.Value);
        }

        if (request.Items is not null)
        {
            budget.UpdateItems(request.Items.Select(i => new BudgetItem(
                i.Id ?? Guid.NewGuid(),
                i.Description.Trim(),
                i.Quantity,
                i.UnitPrice
            )).ToList());
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(budget);
    }

    public async Task<List<BudgetResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var budgets = await dbContext.Budgets
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return budgets.Select(MapToResponse).ToList();
    }

    public async Task<BudgetResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var budget = await dbContext.Budgets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (budget is null) return null;

        return MapToResponse(budget);
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        var budget = await dbContext.Budgets
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (budget is null)
        {
            return false;
        }

        dbContext.Budgets.Remove(budget);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static BudgetResponse MapToResponse(Budget budget)
    {
        return new BudgetResponse(
            budget.Id,
            budget.ClientId,
            budget.VehicleId,
            budget.Items.Select(i => new BudgetItemResponse(
                i.Description,
                i.Quantity,
                i.UnitPrice,
                i.TotalAmount,
                i.Id
            )).ToList(),
            budget.TotalAmount,
            budget.Status,
            budget.CreatedAt
        );
    }
}

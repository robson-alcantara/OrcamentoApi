using Microsoft.EntityFrameworkCore;
using OrcamentoApi.Application.Dtos;
using OrcamentoApi.Domain.Entities;
using OrcamentoApi.Infrastructure.Persistence;

namespace OrcamentoApi.Application.Services;

public sealed class OrcamentoService(AppDbContext dbContext) : IOrcamentoService
{
    public async Task<OrcamentoResponse> CriarAsync(OrcamentoRequest request, CancellationToken cancellationToken)
    {
        var itens = request.Itens.Select(i => new OrcamentoItem(
            i.Id ?? Guid.NewGuid(),
            i.Descricao.Trim(),
            i.Quantidade,
            i.ValorUnitario
        )).ToList();

        var valorTotal = itens.Sum(i => i.ValorTotal);
        var orcamento = new Orcamento(
            request.ClienteId!.Value,
            request.VeiculoId!.Value,
            itens,
            valorTotal
        );

        dbContext.Orcamentos.Add(orcamento);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(orcamento);
    }

    public async Task<OrcamentoResponse?> AtualizarAsync(Guid id, OrcamentoRequest request, CancellationToken cancellationToken)
    {
        var orcamento = await dbContext.Orcamentos
            .Include(x => x.Itens)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (orcamento is null)
        {
            return null;
        }

        if (request.ClienteId.HasValue)
        {
            orcamento.AtualizarClienteId(request.ClienteId.Value);
        }

        if (request.VeiculoId.HasValue)
        {
            orcamento.AtualizarVeiculoId(request.VeiculoId.Value);
        }

        if (request.Itens is not null)
        {
            orcamento.AtualizarItens(request.Itens.Select(i => new OrcamentoItem(
                i.Id ?? Guid.NewGuid(),
                i.Descricao.Trim(),
                i.Quantidade,
                i.ValorUnitario
            )).ToList());
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(orcamento);
    }

    public async Task<List<OrcamentoResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        var orcamentos = await dbContext.Orcamentos
            .Include(o => o.Itens)
            .OrderByDescending(o => o.DataCriacao)
            .ToListAsync(cancellationToken);

        return orcamentos.Select(MapToResponse).ToList();
    }

    public async Task<OrcamentoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var o = await dbContext.Orcamentos
            .Include(x => x.Itens)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (o is null) return null;

        return MapToResponse(o);
    }

    public async Task<bool> RemoverAsync(Guid id, CancellationToken cancellationToken)
    {
        var orcamento = await dbContext.Orcamentos
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (orcamento is null)
        {
            return false;
        }

        dbContext.Orcamentos.Remove(orcamento);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static OrcamentoResponse MapToResponse(Orcamento orcamento)
    {
        return new OrcamentoResponse(
            orcamento.Id,
            orcamento.ClienteId,
            orcamento.VeiculoId,
            orcamento.Itens.Select(i => new OrcamentoItemResponse(
                i.Descricao,
                i.Quantidade,
                i.ValorUnitario,
                i.ValorTotal,
                i.Id
            )).ToList(),
            orcamento.ValorTotal,
            orcamento.Status,
            orcamento.DataCriacao
        );
    }
}

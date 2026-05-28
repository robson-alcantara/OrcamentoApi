namespace OrcamentoApi.Domain.Entities;

public sealed class Orcamento
{
    private Orcamento()
    {
    }

    public Orcamento(int clienteId, int veiculoId, List<OrcamentoItem> itens, decimal valorTotal)
    {
        ClienteId = clienteId;
        VeiculoId = veiculoId;
        Itens = itens;
        ValorTotal = valorTotal;
        Status = "Aberto";
        DataCriacao = DateTime.UtcNow;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public int ClienteId { get; private set; }
    public int VeiculoId { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public decimal ValorTotal { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataFinalizacao { get; private set; }
    public List<OrcamentoItem> Itens { get; private set; } = [];

    public void AtualizarClienteId(int clienteId)
    {
        ClienteId = clienteId;
    }

    public void AtualizarVeiculoId(int veiculoId)
    {
        VeiculoId = veiculoId;
    }

    public void AtualizarItens(List<OrcamentoItem> itens)
    {
        Itens.Clear();
        Itens.AddRange(itens);
        ValorTotal = Itens.Sum(item => item.ValorTotal);
    }
}

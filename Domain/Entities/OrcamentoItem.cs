namespace OrcamentoApi.Domain.Entities;

public sealed class OrcamentoItem
{
    private OrcamentoItem()
    {
    }

    public OrcamentoItem(string descricao, int quantidade, decimal valorUnitario)
    {
        Descricao = descricao;
        Quantidade = quantidade;
        ValorUnitario = valorUnitario;
        ValorTotal = quantidade * valorUnitario;
    }

    public OrcamentoItem(Guid id, string descricao, int quantidade, decimal valorUnitario)
        : this(descricao, quantidade, valorUnitario)
    {
        Id = id;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OrcamentoId { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }
    public decimal ValorUnitario { get; private set; }
    public decimal ValorTotal { get; private set; }
}

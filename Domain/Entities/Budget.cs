namespace OrcamentoApi.Domain.Entities;

public sealed class Budget
{
    private Budget()
    {
    }

    public Budget(int clientId, int vehicleId, List<BudgetItem> items, decimal totalAmount)
    {
        ClientId = clientId;
        VehicleId = vehicleId;
        Items = items;
        TotalAmount = totalAmount;
        Status = "Open";
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public int ClientId { get; private set; }
    public int VehicleId { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public List<BudgetItem> Items { get; private set; } = [];

    public void UpdateClientId(int clientId)
    {
        ClientId = clientId;
    }

    public void UpdateVehicleId(int vehicleId)
    {
        VehicleId = vehicleId;
    }

    public void UpdateItems(List<BudgetItem> items)
    {
        Items.Clear();
        Items.AddRange(items);
        TotalAmount = Items.Sum(item => item.TotalAmount);
    }
}

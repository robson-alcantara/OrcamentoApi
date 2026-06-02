using OrcamentoApi.Application.Dtos;

namespace OrcamentoApi.Application.Validation;

public static class BudgetRequestValidator
{
    public static Dictionary<string, string[]> Validate(BudgetRequest request)
    {
        var errors = new Dictionary<string, List<string>>();

        static void AddError(Dictionary<string, List<string>> errs, string key, string message)
        {
            if (!errs.TryGetValue(key, out var list))
            {
                list = [];
                errs[key] = list;
            }

            list.Add(message);
        }

        if (!request.ClientId.HasValue)
        {
            AddError(errors, "clientId", "clientId is required.");
        }

        if (!request.VehicleId.HasValue)
        {
            AddError(errors, "vehicleId", "vehicleId is required.");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            AddError(errors, "items", "At least one item is required.");
            return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
        }

        ValidateItems(request.Items.Select(i => new BudgetItemValidation(i.Description, i.Quantity, i.UnitPrice)).ToList(), errors);

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }

    public static Dictionary<string, string[]> ValidateUpdate(BudgetRequest request)
    {
        var errors = new Dictionary<string, List<string>>();

        static void AddError(Dictionary<string, List<string>> errs, string key, string message)
        {
            if (!errs.TryGetValue(key, out var list))
            {
                list = [];
                errs[key] = list;
            }

            list.Add(message);
        }

        if (request.ClientId.HasValue && request.ClientId <= 0)
        {
            AddError(errors, "clientId", "clientId must be greater than zero.");
        }

        if (request.VehicleId.HasValue && request.VehicleId <= 0)
        {
            AddError(errors, "vehicleId", "vehicleId must be greater than zero.");
        }

        if (request.Items is not null)
        {
            if (request.Items.Count == 0)
            {
                AddError(errors, "items", "At least one item is required.");
            }
            else
            {
                ValidateItems(request.Items.Select(i => new BudgetItemValidation(i.Description, i.Quantity, i.UnitPrice)).ToList(), errors);
            }
        }

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }

    private static void ValidateItems(List<BudgetItemValidation> items, Dictionary<string, List<string>> errors)
    {
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var keyPrefix = $"items[{i}]";

            if (string.IsNullOrWhiteSpace(item.Description))
            {
                errors.AddError(keyPrefix + ".description", "Description is required.");
            }

            if (item.Quantity <= 0)
            {
                errors.AddError(keyPrefix + ".quantity", "Quantity must be greater than zero.");
            }

            if (item.UnitPrice <= 0)
            {
                errors.AddError(keyPrefix + ".unitPrice", "Unit price must be greater than zero.");
            }
        }
    }

    private sealed record BudgetItemValidation(string Description, int Quantity, decimal UnitPrice);
}

internal static class DictionaryExtensions
{
    public static void AddError(this Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list))
        {
            list = [];
            errors[key] = list;
        }

        list.Add(message);
    }
}

using OrcamentoApi.Application.Dtos;

namespace OrcamentoApi.Application.Validation;

public static class OrcamentoRequestValidator
{
    public static Dictionary<string, string[]> Validar(OrcamentoRequest request)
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

        if (!request.ClienteId.HasValue)
        {
            AddError(errors, nameof(request.ClienteId), "clienteId é obrigatório.");
        }

        if (!request.VeiculoId.HasValue)
        {
            AddError(errors, nameof(request.VeiculoId), "veiculoId é obrigatório.");
        }

        if (request.Itens is null || request.Itens.Count == 0)
        {
            AddError(errors, nameof(request.Itens), "Deve existir pelo menos 1 item.");
            return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
        }

        ValidarItens(request.Itens.Select(i => new OrcamentoItemValidation(i.Descricao, i.Quantidade, i.ValorUnitario)).ToList(), errors);

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }

    public static Dictionary<string, string[]> ValidarAtualizacao(OrcamentoRequest request)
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

        if (request.ClienteId.HasValue && request.ClienteId <= 0)
        {
            AddError(errors, nameof(request.ClienteId), "clienteId deve ser maior que zero.");
        }

        if (request.VeiculoId.HasValue && request.VeiculoId <= 0)
        {
            AddError(errors, nameof(request.VeiculoId), "veiculoId deve ser maior que zero.");
        }

        if (request.Itens is not null)
        {
            if (request.Itens.Count == 0)
            {
                AddError(errors, nameof(request.Itens), "Deve existir pelo menos 1 item.");
            }
            else
            {
                ValidarItens(request.Itens.Select(i => new OrcamentoItemValidation(i.Descricao, i.Quantidade, i.ValorUnitario)).ToList(), errors);
            }
        }

        return errors.ToDictionary(e => e.Key, e => e.Value.ToArray());
    }

    private static void ValidarItens(List<OrcamentoItemValidation> itens, Dictionary<string, List<string>> errors)
    {
        for (var i = 0; i < itens.Count; i++)
        {
            var item = itens[i];
            var keyPrefix = $"itens[{i}]";

            if (string.IsNullOrWhiteSpace(item.Descricao))
            {
                errors.AddError(keyPrefix + ".descricao", "Descrição é obrigatória.");
            }

            if (item.Quantidade <= 0)
            {
                errors.AddError(keyPrefix + ".quantidade", "Quantidade deve ser maior que zero.");
            }

            if (item.ValorUnitario <= 0)
            {
                errors.AddError(keyPrefix + ".valorUnitario", "Valor unitário deve ser maior que zero.");
            }
        }
    }

    private sealed record OrcamentoItemValidation(string Descricao, int Quantidade, decimal ValorUnitario);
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

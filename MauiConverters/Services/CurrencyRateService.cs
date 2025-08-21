namespace MauiConverters.Services;

public interface ICurrencyRateService
{
    DateTime LastUpdated { get; }
    IReadOnlyDictionary<string, decimal> Rates { get; }
    decimal Convert(decimal amount, string from, string to);
}

public class InMemoryRateService : ICurrencyRateService
{
    // Tasas relativas a USD (ejemplo). Actualiza cuando gustes.
    private readonly Dictionary<string, decimal> _rates = new(StringComparer.OrdinalIgnoreCase)
    {
        { "USD", 1.0000m },
        { "PAB", 1.0000m }, // Balboa (paridad con USD)
        { "EUR", 0.9200m },
        { "GBP", 0.7800m },
        { "JPY", 155.0000m },
        { "MXN", 17.0000m }
    };

    public DateTime LastUpdated { get; } = DateTime.Now;
    public IReadOnlyDictionary<string, decimal> Rates => _rates;

    public decimal Convert(decimal amount, string from, string to)
    {
        if (!_rates.ContainsKey(from) || !_rates.ContainsKey(to)) return 0m;
        // Pasar a USD y luego a la moneda destino
        var enUsd = amount / _rates[from];
        return enUsd * _rates[to];
    }
}

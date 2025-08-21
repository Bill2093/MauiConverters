namespace MauiConverters.Services;

public interface IUnitConverterService
{
    IEnumerable<string> GetCategories();
    IEnumerable<string> GetUnits(string category);
    double Convert(string category, string fromUnit, string toUnit, double value);
}

public class UnitConverterService : IUnitConverterService
{
    private const string Longitud = "Longitud";
    private const string Masa = "Masa";
    private const string Temperatura = "Temperatura";
    private const string Volumen = "Volumen";

    private readonly Dictionary<string, Dictionary<string, double>> _linearToBase = new()
    {
        // Base: metro
        [Longitud] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "m", 1.0 },
            { "km", 1000.0 },
            { "mi", 1609.344 },
            { "ft", 0.3048 }
        },
        // Base: kilogramo
        [Masa] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "kg", 1.0 },
            { "lb", 0.45359237 },
            { "g", 0.001 }
        },
        // Base: litro
        [Volumen] = new(StringComparer.OrdinalIgnoreCase)
        {
            { "L", 1.0 },
            { "mL", 0.001 },
            { "gal", 3.785411784 }
        }
    };

    public IEnumerable<string> GetCategories() => new[] { Longitud, Masa, Temperatura, Volumen };

    public IEnumerable<string> GetUnits(string category) =>
        category switch
        {
            Longitud => _linearToBase[Longitud].Keys,
            Masa => _linearToBase[Masa].Keys,
            Volumen => _linearToBase[Volumen].Keys,
            Temperatura => new[] { "°C", "°F", "K" },
            _ => Enumerable.Empty<string>()
        };

    public double Convert(string category, string fromUnit, string toUnit, double value)
    {
        if (category == Temperatura)
            return ConvertTemperature(fromUnit, toUnit, value);

        // Lineales: pasamos a unidad base y luego a la final
        if (!_linearToBase.ContainsKey(category)) return 0;
        var map = _linearToBase[category];
        if (!map.ContainsKey(fromUnit) || !map.ContainsKey(toUnit)) return 0;

        var toBase = value * map[fromUnit];        // a base
        var result = toBase / map[toUnit];         // de base a destino
        return result;
    }

    private static double ConvertTemperature(string from, string to, double v)
    {
        // Normalizamos a Kelvin
        double ToK(string u, double x) => u switch
        {
            "°C" => x + 273.15,
            "°F" => (x - 32) * 5.0 / 9.0 + 273.15,
            "K" => x,
            _ => x
        };
        // Kelvin a destino
        double FromK(string u, double k) => u switch
        {
            "°C" => k - 273.15,
            "°F" => (k - 273.15) * 9.0 / 5.0 + 32,
            "K" => k,
            _ => k
        };

        var k = ToK(from, v);
        return FromK(to, k);
    }
}

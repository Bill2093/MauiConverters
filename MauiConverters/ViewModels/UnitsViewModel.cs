using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiConverters.Services;

namespace MauiConverters.ViewModels;

public class UnitsViewModel : BaseViewModel
{
    private readonly IUnitConverterService _svc;

    public ObservableCollection<string> Categories { get; } = new();
    public ObservableCollection<string> Units { get; } = new();

    private string _category;
    public string Category { get => _category; set { if (SetProperty(ref _category, value)) LoadUnits(); } }

    private string _fromUnit;
    public string FromUnit { get => _fromUnit; set { if (SetProperty(ref _fromUnit, value)) Recalculate(); } }

    private string _toUnit;
    public string ToUnit { get => _toUnit; set { if (SetProperty(ref _toUnit, value)) Recalculate(); } }

    private string _amountText = "1";
    public string AmountText { get => _amountText; set { if (SetProperty(ref _amountText, value)) Recalculate(); } }

    private string _result = "—";
    public string Result { get => _result; set => SetProperty(ref _result, value); }

    public ICommand SwapCommand { get; }

    public UnitsViewModel(IUnitConverterService svc)
    {
        _svc = svc;
        foreach (var c in _svc.GetCategories())
            Categories.Add(c);

        SwapCommand = new Command(() =>
        {
            (FromUnit, ToUnit) = (ToUnit, FromUnit);
        });

        Category = Categories.First(); // Selecciona la primera por defecto
    }

    private void LoadUnits()
    {
        Units.Clear();
        if (string.IsNullOrWhiteSpace(Category)) return;

        foreach (var u in _svc.GetUnits(Category))
            Units.Add(u);

        FromUnit = Units.FirstOrDefault();
        ToUnit = Units.Skip(1).FirstOrDefault() ?? Units.FirstOrDefault();
        Recalculate();
    }

    private void Recalculate()
    {
        if (!double.TryParse(AmountText, System.Globalization.NumberStyles.Any,
                             System.Globalization.CultureInfo.CurrentCulture, out var amount))
        {
            Result = "Valor inválido";
            return;
        }
        if (string.IsNullOrWhiteSpace(Category) || string.IsNullOrWhiteSpace(FromUnit) || string.IsNullOrWhiteSpace(ToUnit))
        {
            Result = "Seleccione opciones";
            return;
        }

        var val = _svc.Convert(Category, FromUnit, ToUnit, amount);
        Result = $"{amount:n4} {FromUnit} = {val:n6} {ToUnit}";
    }
}

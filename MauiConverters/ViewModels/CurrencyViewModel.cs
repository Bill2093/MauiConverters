using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiConverters.Services;

namespace MauiConverters.ViewModels;

public class CurrencyViewModel : BaseViewModel
{
    private readonly ICurrencyRateService _rates;

    public ObservableCollection<string> Currencies { get; } = new();
    private string _from = "USD";
    public string FromCurrency { get => _from; set { if (SetProperty(ref _from, value)) Recalculate(); } }

    private string _to = "PAB";
    public string ToCurrency { get => _to; set { if (SetProperty(ref _to, value)) Recalculate(); } }

    private string _amountText = "1";
    public string AmountText { get => _amountText; set { if (SetProperty(ref _amountText, value)) Recalculate(); } }

    private string _result = "—";
    public string Result { get => _result; set => SetProperty(ref _result, value); }

    public DateTime LastUpdated => _rates.LastUpdated;

    public ICommand SwapCommand { get; }

    public CurrencyViewModel(ICurrencyRateService rates)
    {
        _rates = rates;
        foreach (var c in _rates.Rates.Keys.OrderBy(k => k))
            Currencies.Add(c);

        SwapCommand = new Command(() =>
        {
            (FromCurrency, ToCurrency) = (ToCurrency, FromCurrency);
        });

        Recalculate();
    }

    private void Recalculate()
    {
        if (!decimal.TryParse(AmountText, System.Globalization.NumberStyles.Any,
                              System.Globalization.CultureInfo.CurrentCulture, out var amount))
        {
            Result = "Valor inválido";
            return;
        }

        if (string.IsNullOrWhiteSpace(FromCurrency) || string.IsNullOrWhiteSpace(ToCurrency))
        {
            Result = "Seleccione monedas";
            return;
        }

        var conv = _rates.Convert(amount, FromCurrency, ToCurrency);
        Result = $"{amount:n2} {FromCurrency} = {conv:n4} {ToCurrency}";
    }
}

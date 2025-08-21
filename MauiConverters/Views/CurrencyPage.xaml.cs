using MauiConverters.Services;
using MauiConverters.ViewModels;

namespace MauiConverters.Views;

public partial class CurrencyPage : ContentPage
{
    public CurrencyPage()
    {
        InitializeComponent();
        BindingContext = new CurrencyViewModel(new InMemoryRateService());
    }
}

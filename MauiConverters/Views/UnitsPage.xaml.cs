using MauiConverters.Services;
using MauiConverters.ViewModels;

namespace MauiConverters.Views;

public partial class UnitsPage : ContentPage
{
    public UnitsPage()
    {
        InitializeComponent();
        BindingContext = new UnitsViewModel(new UnitConverterService());
    }
}

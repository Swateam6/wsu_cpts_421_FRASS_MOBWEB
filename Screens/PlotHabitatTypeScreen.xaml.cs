using MOBWEB_TEST.sqllite;

namespace MOBWEB_TEST.Screens;

public partial class PlotHabitatTypeScreen : ContentPage
{
    private readonly LocalDbService _database;

    public PlotHabitatTypeScreen(LocalDbService database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var plots = await _database.GetAllPlotDataAsync();
        PlotPicker.ItemsSource = plots
            .Select((plot, index) => $"Plot {index + 1} ({plot.Latitude:F4}, {plot.Longitude:F4})")
            .ToList();
    }
}

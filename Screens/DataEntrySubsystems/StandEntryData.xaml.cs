namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;
using System.Collections.ObjectModel;

public partial class StandEntryData : ContentPage
{
    private readonly LocalDbService _database;
    private List<stand_data> _availableStands = new();

    public StandEntryData(LocalDbService database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 1. Fetch stands from SQLite
        var dbStands = await _database.GetAllStandDataAsync();

        if (dbStands != null && dbStands.Count > 0)
        {
            _availableStands = dbStands;
            StandPicker.ItemsSource = _availableStands
                .Select(s => $"Stand #{s.Id} - {s.HabitatType}")
                .ToList();

            // Default to the first stand or match CurrentStand if already chosen
            if (DataService.CurrentStand != null && DataService.CurrentStand.StandId > 0)
            {
                int matchIndex = _availableStands.FindIndex(s => s.Id == DataService.CurrentStand.StandId);
                StandPicker.SelectedIndex = matchIndex != -1 ? matchIndex : 0;
            }
            else
            {
                StandPicker.SelectedIndex = 0;
            }
        }
        else
        {
            await DisplayAlert("Notice", "No stands found in database. Please run the seeder.", "OK");
        }
    }
    private void OnStandPickerSelectedIndexChanged(object sender, EventArgs e)
    {
        if (StandPicker.SelectedIndex < 0 || StandPicker.SelectedIndex >= _availableStands.Count)
            return;

        var selectedDbStand = _availableStands[StandPicker.SelectedIndex];

        // Ensure CurrentStand points to this existing database stand
        if (DataService.CurrentStand == null)
        {
            DataService.CurrentStand = new Stand();
        }

        DataService.CurrentStand.StandId = selectedDbStand.Id;
        DataService.CurrentStand.Acres = selectedDbStand.Acres;

        // Populate the entry box directly with the database acreage
        AcresEntry.Text = selectedDbStand.Acres.ToString("F2");

        // Ensure PlotList is initialized and ready
        if (DataService.CurrentStand.PlotList == null)
        {
            DataService.CurrentStand.PlotList = new ObservableCollection<Plot>();
        }
    }

    private void OnPlotTypeSelectedIndexChanged(object sender, EventArgs e)
    {
        // If you only support Fixed Radius now, FixedSection is always active
        if (FixedSection != null)
        {
            FixedSection.IsVisible = true;
        }
    }

    private async void OnStartPlottingClicked(object sender, EventArgs e)
    {
        if (DataService.CurrentStand == null)
        {
            await DisplayAlert("Error", "Please select a stand before continuing.", "OK");
            return;
        }

        // 1. Validate & Parse Stand Acreage
        if (double.TryParse(AcresEntry.Text?.Trim(), out double acres) && acres > 0)
        {
            DataService.CurrentStand.Acres = acres;
        }
        else
        {
            await DisplayAlert("Invalid Acres", "Please enter or select a valid stand acreage.", "OK");
            AcresEntry.Focus();
            return;
        }

        // 2. Validate & Calculate Fixed Radius Plot Size
        DataService.CurrentStand.IsFixedPlot = true;

        if (!double.TryParse(RadiusEntry.Text?.Trim(), out double parsedAcreFraction) || parsedAcreFraction <= 0)
        {
            DataService.CurrentStand.plotSize = parsedAcreFraction;
            await DisplayAlert("Missing Plot Size", "Please enter a valid plot size in acres (e.g., 0.10 for 1/10th acre).", "OK");
            RadiusEntry.Focus();
            return;
        }

        // Calculate circular plot radius in feet: r = sqrt((AcreFraction * 43,560) / π)
        // Example: 0.10 acres -> ~37.24 ft

        if (DataService.CurrentPlot == null)
        {
            DataService.CurrentPlot = new Plot();
        }

       

        // 3. Navigate forward to plot coordinate selection
        await Shell.Current.GoToAsync("PlotCoordinateSet");
    }
}
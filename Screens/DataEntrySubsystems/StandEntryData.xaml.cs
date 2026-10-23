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

        // Default to Fixed-Radius initially
        if (SamplingTypePicker.SelectedIndex < 0)
        {
            SamplingTypePicker.SelectedIndex = 0;
        }

        // Fetch stands from SQLite
        var dbStands = await _database.GetAllStandDataAsync();

        if (dbStands != null && dbStands.Count > 0)
        {
            _availableStands = dbStands;
            StandPicker.ItemsSource = _availableStands
                .Select(s => $"Stand #{s.Id} - {s.HabitatType}")
                .ToList();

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

        if (DataService.CurrentStand == null)
        {
            DataService.CurrentStand = new Stand();
        }

        DataService.CurrentStand.StandId = selectedDbStand.Id;
        DataService.CurrentStand.Acres = selectedDbStand.Acres;

        AcresEntry.Text = selectedDbStand.Acres.ToString("F2");

        if (DataService.CurrentStand.PlotList == null)
        {
            DataService.CurrentStand.PlotList = new ObservableCollection<Plot>();
        }
    }

    private void OnPlotTypeSelectedIndexChanged(object sender, EventArgs e)
    {
        bool isFixed = SamplingTypePicker.SelectedIndex == 0;

        if (FixedSection != null) FixedSection.IsVisible = isFixed;
        if (VariableSection != null) VariableSection.IsVisible = !isFixed;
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

        // 2. Validate Cruise Sampling Parameters
        bool isFixed = SamplingTypePicker.SelectedIndex == 0;
        DataService.CurrentStand.IsFixedPlot = isFixed;

        if (isFixed)
        {
            if (double.TryParse(RadiusEntry.Text?.Trim(), out double parsedAcreFraction) && parsedAcreFraction > 0)
            {
                DataService.CurrentStand.plotSize = parsedAcreFraction; // e.g. 0.10
            }
            else
            {
                await DisplayAlert("Missing Plot Size", "Please enter a valid plot size in acres (e.g., 0.10 for 1/10th acre).", "OK");
                RadiusEntry.Focus();
                return;
            }
        }
        else
        {
            if (BafPicker.SelectedItem != null && double.TryParse(BafPicker.SelectedItem.ToString(), out double parsedBaf) && parsedBaf > 0)
            {
                DataService.CurrentStand.plotSize = parsedBaf; // e.g. 20.0
            }
            else
            {
                await DisplayAlert("Missing BAF", "Please select a Basal Area Factor (BAF) for variable-radius sampling.", "OK");
                BafPicker.Focus();
                return;
            }
        }

        // 3. Initialize active Plot model
        if (DataService.CurrentPlot == null)
        {
            DataService.CurrentPlot = new Plot();
        }

        // 4. Navigate forward to plot coordinate selection
        await Shell.Current.GoToAsync("PlotCoordinateSet");
    }
}
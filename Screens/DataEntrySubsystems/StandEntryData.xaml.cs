namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;
using System.Collections.ObjectModel;

public partial class StandEntryData : ContentPage
{
    private readonly LocalDbService _database;
    private List<stand_data> _availableStands = new();
    private cruise_data? _cruise;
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
        // get cruise data
        _cruise = await _database.GetCurrentCruiseAsync();
        ShowCruiseBanner();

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

    async void OnStandPickerSelectedIndexChanged(object sender, EventArgs e)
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
        await PrefillSamplingAsync(selectedDbStand);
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
            if (double.TryParse(BafEntry.Text?.Trim(), out double parsedBaf) && parsedBaf > 0)
            {
                DataService.CurrentStand.plotSize = parsedBaf;   // e.g. 20 or 12.5
            }
            else
            {
                await DisplayAlert("Missing BAF", "Please enter a Basal Area Factor greater than 0 (for example 20 or 12.5).", "OK");
                BafEntry.Focus();
                return;
            }
        }

        // 3. Initialize active Plot model
        if (DataService.CurrentPlot == null)
        {
            DataService.CurrentPlot = new Plot();
        }

        // record the actual design on the stand's untallied plots; the plan stays in planned_*
        if (_cruise != null && DataService.CurrentStand.StandId > 0)
        {
            int standId = DataService.CurrentStand.StandId;
            bool wantFixed = DataService.CurrentStand.IsFixedPlot;
            double wantSize = DataService.CurrentStand.plotSize;

            var untallied = await _database.GetUntalliedPlotsForStandAsync(standId);
            var changing = untallied.Where(p => p.IsFixedPlot != wantFixed || Math.Abs(p.size - wantSize) > 0.0001).ToList();

            if (changing.Count > 0)
            {
                bool offPlan = wantFixed != _cruise.IsFixedPlot || Math.Abs(wantSize - _cruise.PlotSize) > 0.0001;
                if (offPlan)
                {
                    bool ok = await DisplayAlert("Change Plot Size?",
                        $"The cruise planned {PlanText(_cruise.IsFixedPlot, _cruise.PlotSize)}. " +
                        $"Use {PlanText(wantFixed, wantSize)} for {changing.Count} plot(s) in this stand? The plan stays recorded.",
                        "Change", "Cancel");
                    if (!ok) return;
                }
                await _database.ApplyPlotDesignAsync(standId, wantFixed, wantSize, changing.Select(p => p.Id));
            }
        }

        // 4. Navigate forward to plot coordinate selection
        await Shell.Current.GoToAsync("PlotCoordinateSet");
        
    }
    private void ShowCruiseBanner()
    {
        CruiseBanner.IsVisible = _cruise != null;
        if (_cruise == null) return;

        CruiseBanner.Text = $"Cruise: {_cruise.CruiseName}\nPlanned: {PlanText(_cruise.IsFixedPlot, _cruise.PlotSize)}"
            + (string.IsNullOrWhiteSpace(_cruise.Notes) ? "" : $"\n{_cruise.Notes}");
        FixedSizeLabel.Text = "Plot Radius (feet):";
    }

    private static string PlanText(bool isFixed, double size) =>
        isFixed ? $"{size:0.####} ft radius" : $"BAF {size:0.####}";

    private async Task PrefillSamplingAsync(stand_data stand)
    {
        if (_cruise == null) return;     // no cruise: manual entry, as before

        // start from what this stand is currently set to: its first plot without a tally,
        // else its first plot; the cruise's plan only if the plots carry no size
        var untallied = await _database.GetUntalliedPlotsForStandAsync(stand.Id);
        var reference = untallied.OrderBy(p => p.PlotNumber).FirstOrDefault()
                        ?? (await _database.GetPlotsForStandAsync(stand.Id)).OrderBy(p => p.PlotNumber).FirstOrDefault();

        bool hasSize = reference != null && reference.size > 0;
        double size = hasSize ? reference!.size : _cruise.PlotSize;
        bool isFixed = hasSize ? stand.IsFixedPlot : _cruise.IsFixedPlot;

        SamplingTypePicker.SelectedIndex = isFixed ? 0 : 1;
        if (isFixed) RadiusEntry.Text = size.ToString("0.####");
        else BafEntry.Text = size.ToString("0.####");
    }

}
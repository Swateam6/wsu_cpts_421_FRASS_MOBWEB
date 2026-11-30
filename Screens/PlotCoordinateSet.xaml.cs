using Microsoft.Maui.Controls;
using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;
using System;
using System.Collections.Generic;
using System.Linq;


namespace MOBWEB_TEST.Screens;

public partial class PlotCoordinateSet : ContentPage
{
    private readonly LocalDbService _database;
    private List<plot_data> _availablePlots;
    private List<string> _plotDisplayNames;

    public PlotCoordinateSet(LocalDbService database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 1. Fetch the Kamiak stand from SQLite

        int activeStandId = DataService.CurrentStand?.StandId ?? 0;
        _availablePlots = activeStandId > 0
            ? await _database.GetPlotsForStandAsync(activeStandId)
            : new List<plot_data>();

        _availablePlots = _availablePlots
        .Where(p => p.plotTop == 0 && p.prep == 0)
        .ToList();


        // THE MISSING STEP: Actually grab the plots from the database!
        if (activeStandId != 0)
        {
            _availablePlots = await _database.GetPlotsForStandAsync(activeStandId);
        }
        else
        {
            // Fallback in case the seeder hasn't run properly yet
            _availablePlots = await _database.GetAllPlotDataAsync();
        }

        // 2. Now check if we have data to display
        if (_availablePlots != null && _availablePlots.Count > 0)
        {
            _plotDisplayNames = new List<string>();
            for (int i = 0; i < _availablePlots.Count; i++)
            {
                _plotDisplayNames.Add($"Plot {i + 1} ({_availablePlots[i].Latitude:F4}, {_availablePlots[i].Longitude:F4})");
            }

            PlotList.ItemsSource = _plotDisplayNames;
            StatusLabel.Text = $"Loaded {_availablePlots.Count} plots from database.";
        }
        else
        {
            StatusLabel.Text = "No plots found. Did you run the Kamiak Seeder?";
        }
    }
    private void OnPlotSelected(object sender, SelectionChangedEventArgs e)
    {
        string selectedString = e.CurrentSelection.FirstOrDefault() as string;

    if (selectedString != null && _availablePlots != null)
        {
            int selectedIndex = _plotDisplayNames.IndexOf(selectedString);
        var selectedDbPlot = _availablePlots[selectedIndex]; 

        // User-facing plot count (1, 2, 3...)
        int userPlotNumber = selectedIndex + 1;
            // SQLite database primary key (e.g., 14)
            int databasePlotId = selectedDbPlot.Id; 

        // 1. Ensure Stand container and list exist
        if (DataService.CurrentStand == null)
        {
                DataService.CurrentStand = new Models.Stand(); 
        }

            if (DataService.CurrentStand.PlotList == null) 
        {
                DataService.CurrentStand.PlotList = new System.Collections.ObjectModel.ObservableCollection<Models.Plot>();
        }

            // 2. Check if this plot is already tracked
            var existingPlot = DataService.CurrentStand.PlotList.FirstOrDefault(p => p.PlotNumber == userPlotNumber); 

        if (existingPlot != null) 
        {
                DataService.CurrentPlot = existingPlot; 
        }
        else
            {
                // 3. First time selecting this plot: initialize BOTH TreeList and outList
                DataService.CurrentPlot = new Models.Plot
                {
                    PlotNumber = userPlotNumber,
                    TreeList = new System.Collections.ObjectModel.ObservableCollection<Models.Tree>(),
                    outList = new System.Collections.ObjectModel.ObservableCollection<Models.outtree>()
                };
                DataService.CurrentStand.PlotList.Add(DataService.CurrentPlot); 
        }

            // 4. Map SQLite columns
        DataService.CurrentStand.StandId = selectedDbPlot.ParentStandId; 
        DataService.CurrentPlot.Latitude = selectedDbPlot.Latitude; 
        DataService.CurrentPlot.Longitude = selectedDbPlot.Longitude; 
        DataService.CurrentPlot.Slope = selectedDbPlot.Slope; 
        DataService.CurrentPlot.Aspect = selectedDbPlot.Aspect;
        DataService.CurrentStand.plotSize = selectedDbPlot.size > 0 ? selectedDbPlot.size : 20.0;

        // If your Models.Plot has an Id property, set it here:
        // DataService.CurrentPlot.Id = databasePlotId;

        CoordinatesLabel.Text = $"Target: {selectedDbPlot.Latitude:F5}, {selectedDbPlot.Longitude:F5}"; 
        StatusLabel.Text = $"Plot #{userPlotNumber} (DB #{databasePlotId}) Locked.";

            GoTothePlotCenter.IsEnabled = true; 
    }
    }

    private async void OntoPlotNavClicked(object sender, EventArgs e)
    {
        // Navigate to the plot navigation screen
        await Shell.Current.GoToAsync("LocationDemo");
    }
}
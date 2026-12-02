namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using Microsoft.Maui.Controls;
using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;
using System.Collections.ObjectModel;
using System.Linq;

public partial class SummaryScreen : ContentPage
{
    private readonly ObservableCollection<AuditTreeItem> _auditTrees = new();
    private readonly LocalDbService _localDbService = new();

    public SummaryScreen()
    {
        InitializeComponent();
        TreesCollectionView.ItemsSource = _auditTrees;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshAuditView();
    }

    private void RefreshAuditView()
    {
        _auditTrees.Clear();

        string standIdentifier = DataService.CurrentStand?.StandId.ToString() ?? "Plot Audit";
        StandNameLabel.Text = $"Stand: {standIdentifier}";

        int inTreeCount = DataService.CurrentPlot?.TreeList?.Count ?? 0;
        int outTreeCount = DataService.CurrentPlot?.outList?.Count ?? 0;
        int defectCount = DataService.CurrentPlot?.TreeList?.Sum(t => t.DefectList?.Count ?? 0) ?? 0;

        StandTotalsLabel.Text = $"Totals: 1 Plots | {inTreeCount} Trees | {defectCount} Defects | {outTreeCount} Out Trees";

        int plotNum = DataService.CurrentPlot?.PlotNumber ?? 1;

        var mergedSweepList = new List<AuditTreeItem>();

        // 1. Map IN Trees
        if (DataService.CurrentPlot?.TreeList != null)
        {
            foreach (var tree in DataService.CurrentPlot.TreeList)
            {
                int treeNumber = tree.RotationNumber > 0 ? tree.RotationNumber : tree.Id;
                int defectsOnTree = tree.DefectList?.Count ?? 0;
                bool isComplete = tree.Height > 0;

                mergedSweepList.Add(new AuditTreeItem
                {
                    RotationIndex = treeNumber,
                    DisplayTitle = $"Plot {plotNum} - Stem #{treeNumber} (IN)",
                    DetailsText = $"Species: {tree.Species} | DBH: {tree.Dbh:F1}\" | Ht: {tree.Height:F0}' | Defects: {defectsOnTree}",
                    StatusText = isComplete ? "Complete" : "Needs Ht",
                    StatusColor = isComplete ? PaletteColor("Primary") : PaletteColor("Magenta")
                });
            }
        }

        // 2. Map OUT Trees
        if (DataService.CurrentPlot?.outList != null)
        {
            foreach (var outTree in DataService.CurrentPlot.outList)
            {
                int outNumber = outTree.Id;

                mergedSweepList.Add(new AuditTreeItem
                {
                    RotationIndex = outNumber,
                    DisplayTitle = $"Plot {plotNum} - Stem #{outNumber} (OUT)",
                    DetailsText = $"Species: {outTree.Species} | DBH: {outTree.Dbh:F1}\"",
                    StatusText = "OUT",
                    StatusColor = PaletteColor("Gray500")
                });
            }
        }

        // 3. Render items in continuous clockwise order
        foreach (var item in mergedSweepList.OrderBy(x => x.RotationIndex))
        {
            _auditTrees.Add(item);
        }

        // Show warning if any IN trees lack heights
        bool hasIncomplete = DataService.CurrentPlot?.TreeList?.Any(t => t.Height <= 0) ?? false;
        DataQualityWarningLabel.IsVisible = hasIncomplete;
    }

    private async void OnChangeBoundaryClicked(object sender, System.EventArgs e)
    {
        await Shell.Current.GoToAsync("ChangeInOutTree");
    }

    private async void OnSaveStandSqlClicked(object sender, System.EventArgs e)
    {
        if (DataService.CurrentStand == null)
        {
            await DisplayAlert("Error", "No stand data found to save.", "OK");
            return;
        }

        // Check if any IN trees are unmeasured
        var unmeasuredTrees = DataService.CurrentPlot?.TreeList?
            .Where(t => t.Height <= 0)
            .Select(t => t.Id)
            .ToList();

        if (unmeasuredTrees != null && unmeasuredTrees.Any())
        {
            bool proceedAnyway = await DisplayAlert(
                "Missing Heights",
                $"Tree(s) #{string.Join(", #", unmeasuredTrees)} are marked IN but have 0 ft height. Upload anyway?",
                "Upload Anyway",
                "Review Stems"
            );

            if (!proceedAnyway) return;
        }

        if (!await IsStandHabitatConfirmedAsync(DataService.CurrentStand))
        {
            bool saveAnyway = await DisplayAlert(
                "Stand Habitat Type Not Confirmed",
                "The stand habitat type hasn't been confirmed. Save anyway?",
                "Save Anyway",
                "Review Habitat"
            );

            if (!saveAnyway)
            {
                await Shell.Current.GoToAsync("HabitatTypeSummary");
                return;
            }
        }

        // Ensure CurrentPlot is attached to Stand.PlotList before batching
        if (DataService.CurrentStand.PlotList == null)
        {
            DataService.CurrentStand.PlotList = new ObservableCollection<Plot>();
        }

        if (DataService.CurrentPlot != null && !DataService.CurrentStand.PlotList.Contains(DataService.CurrentPlot))
        {
            DataService.CurrentStand.PlotList.Add(DataService.CurrentPlot);
        }

        SaveStandSqlButton.IsEnabled = false;

        bool success = await _localDbService.SaveStandBatchAsync(DataService.CurrentStand);

        SaveStandSqlButton.IsEnabled = true;

        if (success)
        {
            await DisplayAlert("Database Success", "Stand, plots, and stems committed to SQLite.", "View Tables");
            await Shell.Current.GoToAsync("///DatabaseTestScreen");
        }
        else
        {
            await DisplayAlert("Database Error", "Failed to commit stand records to SQLite.", "OK");
        }
    }

    /// <summary>
    /// True when the stand habitat type was confirmed this session, or in an earlier session
    /// and already saved to SQLite.
    /// </summary>
    private async Task<bool> IsStandHabitatConfirmedAsync(Stand stand)
    {
        if (stand.HabitatSelection != null) return true;
        if (stand.StandId <= 0) return false;

        // Adds the habitat columns on installs that predate them before reading.
        await _localDbService.InitAsync();
        var savedStand = await _localDbService.GetStandDataByIdAsync(stand.StandId);
        return savedStand?.ConfirmedHabitatFvsCode != null;
    }

    private async void OnReviewHabitatClicked(object sender, System.EventArgs e)
    {
        await Shell.Current.GoToAsync("HabitatTypeSummary");
    }

    private async void OnPlotHabitatClicked(object sender, System.EventArgs e)
    {
        await Shell.Current.GoToAsync("PlotHabitatType");
    }

    private async void OnFinishedPlotClicked(object sender, System.EventArgs e)
    {
        // Checks memory only: a plot confirmed in an earlier session warns again (see docs/habitat-type-navigation-plan.md).
        var plot = DataService.CurrentPlot;
        if (plot != null && plot.HabitatRecord == null)
        {
            bool continueAnyway = await DisplayAlert(
                "Plot Habitat Type Not Recorded",
                $"No habitat type has been recorded for plot {plot.PlotNumber}. Continue anyway?",
                "Continue Anyway",
                "Set Habitat Type"
            );

            if (!continueAnyway)
            {
                await Shell.Current.GoToAsync("PlotHabitatType");
                return;
            }
        }

        await Shell.Current.GoToAsync("PlotCoordinateSet");
    }

    public class AuditTreeItem
    {
        public int RotationIndex { get; set; }
        public string DisplayTitle { get; set; }
        public string DetailsText { get; set; }
        public string StatusText { get; set; }
        public Color StatusColor { get; set; }
    }

    private static Color PaletteColor(string key)
    {
        var resources = Microsoft.Maui.Controls.Application.Current?.Resources
            ?? throw new InvalidOperationException("Application resources are unavailable.");

        if (resources.TryGetValue(key, out var value) && value is Color color)
            return color;

        throw new InvalidOperationException($"Palette color '{key}' is not defined.");
    }
}
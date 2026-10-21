namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using Microsoft.Maui.Controls;
using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using System.Collections.ObjectModel;
using System.Linq;

public partial class SummaryScreen : ContentPage
{
    private readonly ObservableCollection<AuditTreeItem> _auditTrees = new();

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

        // 1. Fix missing Stand header text
        string standIdentifier =  DataService.CurrentStand?.StandId.ToString()
                                 ?? "Plot Audit";
        StandNameLabel.Text = $"Stand: {standIdentifier}";

        int inTreeCount = DataService.CurrentPlot?.TreeList?.Count ?? 0;
        int outTreeCount = DataService.CurrentPlot?.outList?.Count ?? 0;
        int defectCount = DataService.CurrentPlot?.TreeList?
            .Sum(t => t.DefectList?.Count ?? 0) ?? 0;

        StandTotalsLabel.Text = $"Totals: 1 Plots | {inTreeCount} Trees | {defectCount} Defects | {outTreeCount} Out Trees";

        int plotNum = DataService.CurrentPlot?.PlotNumber ?? 1;

        // 2. Add IN trees (using RotationNumber instead of raw SQLite Id to prevent collision)
        if (DataService.CurrentPlot?.TreeList != null)
        {
            foreach (var tree in DataService.CurrentPlot.TreeList)
            {
                int treeNumber = tree.RotationNumber > 0 ? tree.RotationNumber : tree.Id;
                int defectsOnTree = tree.DefectList?.Count ?? 0;

                _auditTrees.Add(new AuditTreeItem
                {
                    DisplayTitle = $"Plot {plotNum} - Tree #{treeNumber}",
                    DetailsText = $"Species: {tree.Species} | DBH: {tree.Dbh}\" | Ht: {tree.Height:F0}' | Defects: {defectsOnTree}",
                    StatusText = tree.IsComplete ? "Complete" : "Incomplete",
                    StatusColor = tree.IsComplete ? Colors.Green : Colors.OrangeRed
                });
            }
        }

        // 3. Add OUT trees (prefix explicitly as Candidate/OUT to avoid duplicate tree numbers)
        if (DataService.CurrentPlot?.outList != null)
        {
            int outCounter = 1;
            foreach (var outTree in DataService.CurrentPlot.outList)
            {
                _auditTrees.Add(new AuditTreeItem
                {
                    DisplayTitle = $"Plot {plotNum} - Candidate OUT #{outCounter++}",
                    DetailsText = $"[OUT] Species: {outTree.Species} | DBH: {outTree.Dbh}\"",
                    StatusText = "OUT Tree",
                    StatusColor = Colors.OrangeRed
                });
            }
        }

        // Check for any incomplete IN trees across the plot
        bool hasIncomplete = DataService.CurrentPlot?.TreeList?.Any(t => !t.IsComplete) ?? false;
        DataQualityWarningLabel.IsVisible = hasIncomplete;
    }

    private async void OnChangeBoundaryClicked(object sender, System.EventArgs e)
    {
        await Shell.Current.GoToAsync("ChangeInOutTree");
    }

    private async void OnSaveStandSqlClicked(object sender, System.EventArgs e)
    {
        await Shell.Current.GoToAsync("DatabaseTestScreen");
    }

    private async void OnFinishedPlotClicked(object sender, System.EventArgs e)
    {
        await Shell.Current.GoToAsync("PlotCoordinateSet");
    }

    public class AuditTreeItem
    {
        public string DisplayTitle { get; set; }
        public string DetailsText { get; set; }
        public string StatusText { get; set; }
        public Color StatusColor { get; set; }
    }
}
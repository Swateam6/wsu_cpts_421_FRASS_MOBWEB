using Microsoft.Maui.Devices.Sensors;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

public partial class TreeEntryPage : ContentPage
{
    public TreeEntryPage()
    {
        InitializeComponent();
    }
    public static int GetNextPlotTreeNumber()
    {
        if (DataService.CurrentPlot == null) return 1;

        int maxIn = DataService.CurrentPlot.TreeList?.Any() == true
            ? DataService.CurrentPlot.TreeList.Max(t => t.Id)
            : 0;

        int maxOut = DataService.CurrentPlot.outList?.Any() == true
            ? DataService.CurrentPlot.outList.Max(o => o.Id)
            : 0;

        return Math.Max(maxIn, maxOut) + 1;
    }

    private async void OnSaveTreeData(object sender, EventArgs e)
    {
        if (DataService.CurrentTree == null)
        {
            await DisplayAlert("No Tree Selected", "Please enter tree details first.", "OK");
            return;
        }

        string species = SpeciesEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(species))
        {
            await DisplayAlert("Missing Species", "Please enter a valid species code.", "OK");
            SpeciesEntry.Focus();
            return;
        }

        if (!double.TryParse(DbhEntry.Text?.Trim(), out double dbh) || dbh <= 0)
        {
            await DisplayAlert("Invalid DBH", "Please enter a valid DBH greater than 0.", "OK");
            DbhEntry.Focus();
            return;
        }


        bool methodIsFixed = DataService.CurrentStand?.IsFixedPlot ?? false;
        double currentSize = DataService.CurrentStand.plotSize;


        // 1. Assign values to active tree
        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Species = species;
        DataService.CurrentTree.Dbh = dbh;
        DataService.CurrentTree.Id = GetNextPlotTreeNumber();

        // 2. Commit into CurrentPlot.TreeList
        DataService.SaveTreeToPlot();
        
        await DisplayAlert("Saved", $"Tree #{DataService.CurrentTree.Id} saved to plot.", "OK");
        DataService.StartNewTree();

        // 3. Clear inputs for next tree
        SpeciesEntry.Text = string.Empty;
        DbhEntry.Text = string.Empty;
        SpeciesEntry.Focus();
    }

    private async void OnOutTreeClicked(object sender, EventArgs e)
    {
        if (DataService.CurrentTree == null)
        {
            await DisplayAlert("No Tree Selected", "Please enter tree details first.", "OK");
            return;
        }

        string species = SpeciesEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(species))
        {
            await DisplayAlert("Missing Species", "Please enter a valid species code.", "OK");
            SpeciesEntry.Focus();
            return;
        }

        if (!double.TryParse(DbhEntry.Text?.Trim(), out double dbh) || dbh <= 0)
        {
            await DisplayAlert("Invalid DBH", "Please enter a valid DBH greater than 0.", "OK");
            DbhEntry.Focus();
            return;
        }


        bool methodIsFixed = DataService.CurrentStand?.IsFixedPlot ?? false;
        double currentSize = DataService.CurrentStand.plotSize;


        // 1. Assign values to active tree
        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Species = species;
        DataService.CurrentOut.Dbh = dbh;
        DataService.CurrentOut.Id = GetNextPlotTreeNumber();

        // 2. Commit into CurrentPlot.TreeList
        DataService.SaveOutToPlot();

        await DisplayAlert("Saved", $"Tree #{DataService.CurrentOut.Id} saved to plot.", "OK");
        DataService.newOut();

        // 3. Clear inputs for next tree
        SpeciesEntry.Text = string.Empty;
        DbhEntry.Text = string.Empty;
        SpeciesEntry.Focus();
    }

    private async void OnHeightClicked(object sender, EventArgs e)
    {
        int newTreeNumber = (DataService.CurrentPlot.TreeList?.Count ?? 0) + 1;

        // 4. Alert using the exact number that was assigned
       
        SpeciesEntry.Text = string.Empty;
        DbhEntry.Text = string.Empty;
        

        await Shell.Current.GoToAsync("TreeHeightEntryPage");
    }

    private async void OnNotSureClicked(object sender, EventArgs e)
    {
        // Save current draft inputs to DataService before navigating
        if (DataService.CurrentTree != null)
        {
            DataService.CurrentTree.Species = SpeciesEntry.Text?.Trim() ?? string.Empty;

            if (double.TryParse(DbhEntry.Text, out double dbh))
                DataService.CurrentTree.Dbh = dbh;
        }

        // Push to your TreeOutCheck page
        await Shell.Current.GoToAsync("TreeOutCheck");
    }
}
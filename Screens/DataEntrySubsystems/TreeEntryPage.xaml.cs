using Microsoft.Maui.Devices.Sensors;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

public partial class TreeEntryPage : ContentPage
{
    public TreeEntryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // If returning from TreeOutCheck or Height entry where a tree was created, clear inputs
        if (DataService.CurrentTree == null || DataService.CurrentTree.Dbh == 0)
        {
            SpeciesEntry.Text = string.Empty;
            DbhEntry.Text = string.Empty;
        }
        else
        {
            // Restore draft values if returning without saving
            SpeciesEntry.Text = DataService.CurrentTree.Species;
            DbhEntry.Text = DataService.CurrentTree.Dbh > 0 ? DataService.CurrentTree.Dbh.ToString("F1") : string.Empty;
        }
    }

    private async void OnSaveTreeData(object sender, EventArgs e)
    {
        if (DataService.CurrentTree == null)
        {
            DataService.StartNewTree();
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

        int assignedRotationId = DataService.GetNextRotationNumber();

        // 1. Assign values to active IN tree
        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Species = species;
        DataService.CurrentTree.Dbh = dbh;
        DataService.CurrentTree.Id = assignedRotationId;
        DataService.CurrentTree.RotationNumber = assignedRotationId;

        // 2. Commit into CurrentPlot.TreeList
        DataService.SaveTreeToPlot();

        await DisplayAlert("Saved", $"Tree #{assignedRotationId} saved to plot (IN).", "OK");
        DataService.StartNewTree();

        // 3. Clear inputs for next stem
        SpeciesEntry.Text = string.Empty;
        DbhEntry.Text = string.Empty;
        SpeciesEntry.Focus();
    }

    private async void OnOutTreeClicked(object sender, EventArgs e)
    {
        if (DataService.CurrentOut == null)
        {
            DataService.newOut();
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

        int assignedRotationId = DataService.GetNextRotationNumber();

        // 1. Assign values to active OUT tree
        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Species = species;
        DataService.CurrentOut.Dbh = dbh;
        DataService.CurrentOut.Id = assignedRotationId;
        DataService.CurrentOut.RotationNumber = assignedRotationId;

        // 2. Commit into CurrentPlot.outList
        DataService.SaveOutToPlot();

        await DisplayAlert("Saved", $"Tree #{assignedRotationId} saved to plot (OUT).", "OK");
        DataService.newOut();

        // 3. Clear inputs for next stem
        SpeciesEntry.Text = string.Empty;
        DbhEntry.Text = string.Empty;
        SpeciesEntry.Focus();
    }

    private async void OnHeightClicked(object sender, EventArgs e)
    {
        // Warning confirmation check
        bool proceed = await DisplayAlert(
            "Plot Tally Confirmation",
            "Have you entered all the trees you wanted to for this plot?",
            "Yes, Log Heights",
            "No, Stay Here"
        );

        if (!proceed)
        {
            return; // Cruiser chose to remain on the tally page
        }

        // Navigate to height calculation screen
        await Shell.Current.GoToAsync("TreeHeightEntryPage");
    }

    private async void OnNotSureClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TreeOutCheck");
    }
}
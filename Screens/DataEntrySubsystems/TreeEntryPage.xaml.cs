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

        
    }

    private async void OnSaveTreeData(object sender, EventArgs e)
    {
        if (DataService.CurrentTree == null)
        {
            DataService.StartNewTree();
        }

        string species = SpeciesPicker.SelectedItem.ToString();
        if (string.IsNullOrWhiteSpace(species))
        {
            await DisplayAlert("Missing Species", "Please enter a valid species code.", "OK");
            return;
        }

       

        int assignedRotationId = DataService.GetNextRotationNumber();

        // 1. Assign values to active IN tree
        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Species = species;
        DataService.CurrentTree.Id = assignedRotationId;
        DataService.CurrentTree.RotationNumber = assignedRotationId;

        // 2. Commit into CurrentPlot.TreeList
        DataService.SaveTreeToPlot();

        await DisplayAlert("Saved", $"Tree #{assignedRotationId} saved to plot (IN).", "OK");
        DataService.StartNewTree();
        SpeciesPicker.SelectedIndex = -1;

        // 3. Clear inputs for next stem



    }

    private async void OnOutTreeClicked(object sender, EventArgs e)
    {
        if (DataService.CurrentOut == null)
        {
            DataService.newOut();
        }

        string species = SpeciesPicker.SelectedItem.ToString();
        if (string.IsNullOrWhiteSpace(species))
        {
            await DisplayAlert("Missing Species", "Please enter a valid species code.", "OK");
            
            return;
        }

       

        int assignedRotationId = DataService.GetNextRotationNumber();

        // 1. Assign values to active OUT tree
        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Species = species;
        DataService.CurrentOut.Id = assignedRotationId;
        DataService.CurrentOut.RotationNumber = assignedRotationId;

        // 2. Commit into CurrentPlot.outList
        DataService.SaveOutToPlot();

        await DisplayAlert("Saved", $"Tree #{assignedRotationId} saved to plot (OUT).", "OK");
        DataService.newOut();
        SpeciesPicker.SelectedIndex = -1;

        // 3. Clear inputs for next stem



    }

    private async void OnTreeOutCheckClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TreeOutCheck");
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

   
}
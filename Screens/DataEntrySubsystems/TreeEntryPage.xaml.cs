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
        DataService.StartNewTree();
        DataService.newOut();
        SpeciesPicker.SelectedIndex = -1;
    }

    private async void OnSaveTreeData(object sender, EventArgs e)
    {
        if (SpeciesPicker.SelectedItem == null)
        {
            await DisplayAlert("Missing Species", "Please select a valid species.", "OK");
            return;
        }

        string species = SpeciesPicker.SelectedItem.ToString()!;
        DataService.StartNewTree();

        int assignedRotationId = DataService.GetNextRotationNumber();

        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Species = species;
        DataService.CurrentTree.Id = assignedRotationId;
        DataService.CurrentTree.RotationNumber = assignedRotationId;

        DataService.SaveTreeToPlot();

        await DisplayAlert("Saved", $"Tree #{assignedRotationId} saved to plot (IN).", "OK");
        DataService.StartNewTree();
        SpeciesPicker.SelectedIndex = -1;
    }

    private async void OnOutTreeClicked(object sender, EventArgs e)
    {
        if (SpeciesPicker.SelectedItem == null)
        {
            await DisplayAlert("Missing Species", "Please select a valid species.", "OK");
            return;
        }

        string species = SpeciesPicker.SelectedItem.ToString()!;
        DataService.newOut();

        int assignedRotationId = DataService.GetNextRotationNumber();

        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Species = species;
        DataService.CurrentOut.Id = assignedRotationId;
        DataService.CurrentOut.RotationNumber = assignedRotationId;

        DataService.SaveOutToPlot();

        await DisplayAlert("Saved", $"Tree #{assignedRotationId} saved to plot (OUT).", "OK");
        DataService.newOut();
        SpeciesPicker.SelectedIndex = -1;
    }

    private async void OnTreeOutCheckClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TreeOutCheck");
    }

    private async void OnHeightClicked(object sender, EventArgs e)
    {
        bool proceed = await DisplayAlert(
            "Plot Tally Confirmation",
            "Have you entered all the trees you wanted to for this plot?",
            "Yes, Log Heights",
            "No, Stay Here"
        );

        if (!proceed)
        {
            return;
        }

        await Shell.Current.GoToAsync("TreeHeightEntryPage");
    }
}
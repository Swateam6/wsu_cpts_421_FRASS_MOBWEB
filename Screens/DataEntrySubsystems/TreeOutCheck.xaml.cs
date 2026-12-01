namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;

public partial class TreeOutCheck : ContentPage
{
    private double _slope = 0.0;
    private double _dbh = 0.0;
    private double _maxDistance = 0.0;

    public TreeOutCheck()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (SpeciesPicker.SelectedIndex == -1)
        {
            DisplayAlert("Validation", "Please select a tree species.", "OK");
            return;
        }

        if (!double.TryParse(DbhEntry.Text, out double dbh) || dbh <= 0)
        {
            DisplayAlert("Validation", "Please enter a valid DBH greater than 0.", "OK");
            return;
        }

        // Use 0 degrees slope if left blank
        double parsedSlope = 0.0;
        if (!string.IsNullOrWhiteSpace(SlopeEntry.Text) && !double.TryParse(SlopeEntry.Text, out parsedSlope))
        {
            DisplayAlert("Validation", "Please enter a valid slope in degrees.", "OK");
            return;
        }

        _slope = parsedSlope;
        _dbh = dbh;

        _maxDistance = ForestyMath.IsTreeIn(
            _dbh,
            DataService.CurrentStand.plotSize,
            DataService.CurrentStand.isFixed,
            _slope
        );

        MaxDistanceLabel.Text = $"{_maxDistance:F1} FT";

        MaxDistanceCard.IsVisible = true;
        DecisionButtonGrid.IsVisible = true;
    }

    private async void OnTreeInClicked(object sender, EventArgs e)
    {
        if (DataService.CurrentTree == null)
            DataService.StartNewTree();

        int rotationNum = DataService.GetNextRotationNumber();
        string species = SpeciesPicker.SelectedItem?.ToString();

        DataService.CurrentTree.Id = rotationNum;
        DataService.CurrentTree.RotationNumber = rotationNum;
        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Species = species;
        DataService.CurrentTree.Dbh = _dbh;
        DataService.CurrentTree.Height = 0; // Flags NeedsMeasurement for height entry

        DataService.SaveTreeToPlot();
        DataService.StartNewTree();

        await Shell.Current.GoToAsync("..");
    }

    private async void OnTreeOutClicked(object sender, EventArgs e)
    {
        if (DataService.CurrentOut == null)
            DataService.newOut();

        int rotationNum = DataService.GetNextRotationNumber();
        string species = SpeciesPicker.SelectedItem?.ToString();

        DataService.CurrentOut.Id = rotationNum;
        DataService.CurrentOut.RotationNumber = rotationNum;
        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Species = species;
        DataService.CurrentOut.Dbh = _dbh;

        DataService.SaveOutToPlot();
        DataService.newOut();

        await Shell.Current.GoToAsync("..");
    }
}
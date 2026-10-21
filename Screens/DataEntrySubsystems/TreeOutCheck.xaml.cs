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
        if (string.IsNullOrWhiteSpace(SpeciesEntry.Text))
        {
            DisplayAlert("Validation", "Please enter a species.", "OK");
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

        double maxPlotDistance = ForestyMath.GetMaxObservedPlotDistance(
        DataService.CurrentPlot,
        DataService.CurrentStand.plotSize,
        DataService.CurrentStand.isFixed,
        _slope
    );

        MaxDistanceLabel.Text = $"{_maxDistance:F1} FT";
        MaxPlotDistanceLabel.Text = maxPlotDistance > 0 ? $"{maxPlotDistance:F1} FT" : $"{_maxDistance:F1} FT";
        MaxDistanceCard.IsVisible = true;
        DecisionButtonGrid.IsVisible = true;
    }

    private async void OnTreeInClicked(object sender, EventArgs e)
    {
        int rotationNum = DataService.GetNextRotationNumber();

        DataService.CurrentTree.Id = rotationNum;
        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Species = SpeciesEntry.Text.Trim();
        DataService.CurrentTree.Dbh = _dbh;
        DataService.CurrentTree.Height = 0; // Flags NeedsMeasurement for height entry

        DataService.SaveTreeToPlot();
        DataService.StartNewTree();

        await Shell.Current.GoToAsync("..");
    }

    private async void OnTreeOutClicked(object sender, EventArgs e)
    {
        int rotationNum = DataService.GetNextRotationNumber();

        DataService.CurrentOut.Id = rotationNum;
        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Species = SpeciesEntry.Text.Trim();
        DataService.CurrentOut.Dbh = _dbh;

        DataService.SaveOutToPlot();
        DataService.newOut();

        await Shell.Current.GoToAsync("..");
    }
}
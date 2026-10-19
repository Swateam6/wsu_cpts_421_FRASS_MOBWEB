namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;
public partial class TreeOutCheck : ContentPage
{
    double slope = 0.0;
    private double _dbh;
    private double maxDistance;


    public TreeOutCheck()
	{
		InitializeComponent();
	}
    private void OnCalculateClicked(object sender, EventArgs e)
	{
        if(SpeciesEntry.Text!=null)
        {
            if (double.TryParse(DbhEntry.Text, out double dbh) && double.TryParse(DistanceEntry.Text, out double distance))
            {
                if (double.TryParse(SlopeEntry.Text, out double parsedSlope))
                {
                    slope = parsedSlope;
                    _dbh = dbh;
                    maxDistance = (ForestyMath.IsTreeIn(dbh, DataService.CurrentStand.plotSize, DataService.CurrentStand.isFixed, slope));
                    MaxDistanceLabel.IsVisible = true;
                    MaxDistanceLabel.Text= $"{maxDistance:F1} FT";
                    MeasuredDistanceComparisonLabel.IsVisible = true;
                    double.TryParse(HDEntry.Text, out double horizantalDistance);
                    horizantalDistance = horizantalDistance * Math.Cos(slope);
                    MeasuredDistanceComparisonLabel.Text = $"{horizantalDistance:F1} FT";
                    DecisionButtonGrid.IsVisible = true;

                }
            }
        
        }
	}


    private async void OnTreeInClicked(object sender, EventArgs e)
    {
        string speices = SpeciesEntry.Text;
        var tree = new Tree
        {
            plotID = DataService.CurrentPlot.PlotNumber,
            Species = speices,
            Dbh = _dbh,
        };
        DataService.CurrentTree = tree;
        DataService.SaveTreeToPlot();
        DataService.StartNewTree();
        await Shell.Current.GoToAsync("TreeEntryPage");
    }
    private async void OnTreeOutClicked(object sender, EventArgs e)
    {
        string speices = SpeciesEntry.Text;
        var outTree = new outtree
        {
            standID = DataService.CurrentStand.StandId,
            Species = speices,
            Dbh = _dbh,
        };
        DataService.CurrentOut = outTree;
        DataService.SaveOutToStand();
        DataService.newOut();
        await Shell.Current.GoToAsync("TreeEntryPage");

    }
}
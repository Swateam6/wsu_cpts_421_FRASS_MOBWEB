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
            if (double.TryParse(DbhEntry.Text, out double dbh))
            {
                if (double.TryParse(SlopeEntry.Text, out double parsedSlope))
                {
                    slope = parsedSlope;
                    _dbh = dbh;
                    maxDistance = (ForestyMath.IsTreeIn(dbh, DataService.CurrentStand.plotSize, DataService.CurrentStand.isFixed, slope));
                    MaxDistanceCard.IsVisible = true;
                    MaxDistanceLabel.Text= $"{maxDistance:F1} FT";
                    DecisionButtonGrid.IsVisible = true;

                }
            }
        
        }
	}


    private async void OnTreeInClicked(object sender, EventArgs e)
    {
        string speices = SpeciesEntry.Text;


        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Dbh = _dbh;
        DataService.CurrentTree.Species = speices;
        DataService.CurrentTree.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentTree.Id = (DataService.CurrentPlot.TreeList?.Count ?? 0) + 1;
        DataService.SaveTreeToPlot();
        DataService.StartNewTree();
        await Shell.Current.GoToAsync("..");
    }
    private async void OnTreeOutClicked(object sender, EventArgs e)
    {
        string speices = SpeciesEntry.Text;
        DataService.CurrentOut.Dbh = _dbh;
        DataService.CurrentOut.Species = speices;
        DataService.CurrentOut.plotID = DataService.CurrentPlot.PlotNumber;
        DataService.CurrentOut.Id = (DataService.CurrentPlot.outList?.Count ?? 0) + 1;

        DataService.SaveOutToPlot();
        DataService.newOut();
        await Shell.Current.GoToAsync("..");

    }
}
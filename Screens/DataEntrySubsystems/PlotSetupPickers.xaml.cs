using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

public partial class PlotSetupPickers : ContentPage
{
	public PlotSetupPickers()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        PlotIdLabel.Text = DataService.CurrentPlot.PlotNumber.ToString();
    }
    private async void OnTakePhotosClicked(object sender, EventArgs e)
    {
        // Prompt for layer choice and navigate to camera screen

        await Shell.Current.GoToAsync("PlotEntryScreen");
    }
    private void OnTopoPositionChanged(object sender,EventArgs e)
    {
        if(DataService.CurrentPlot != null)
        {
            if (TopoPositionPicker.SelectedIndex >= 0)
            {
                DataService.CurrentPlot.topoGraphicPosition = TopoPositionPicker.SelectedIndex + 1;
            }
        }
    }
    private void OnSitePrepChanged(object sender, EventArgs e)
    {
        if(DataService.CurrentPlot!=null)
        {
            if (SitePrepPicker.SelectedIndex >= 0)
            {
                DataService.CurrentPlot.plotPrep = SitePrepPicker.SelectedIndex + 1;
            }
        }
        
    }
    
        
    
}
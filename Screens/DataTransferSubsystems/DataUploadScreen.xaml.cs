using MOBWEB_TEST.Services;
using MOBWEB_TEST.sqllite;

namespace MOBWEB_TEST.Screens.DataTransferSubsystems;

public partial class DataUploadScreen : ContentPage
{
    private readonly LocalDbService _dbService = new LocalDbService();

    public DataUploadScreen()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await PrintDatabaseContents();
    }

    private async void OnBackToHubClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("DataOverviewScreen");
    }

    private async void OnUploadDataClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        if (button != null) button.IsEnabled = false;

        try
        {
            string dbPath = _dbService.GetCurrentDatabasePath();
            var result = await AuthService.UploadDatabaseAsync(dbPath);

            switch (result)
            {
                case AuthService.UploadResult.Success:
                    await DisplayAlert("Success",
                        "Your database was uploaded. Reload the Flex Cruiser Data Transfer page on the website to see it.", "OK");
                    break;

                case AuthService.UploadResult.NotLoggedIn:
                    await DisplayAlert("Login Required",
                        "Your FRASS session has expired. Please log in again.", "OK");
                    break;

                case AuthService.UploadResult.NetworkError:
                    await DisplayAlert("No Connection",
                        "Could not reach the FRASS server. Check your connection and try again.", "OK");
                    break;

                default:
                    await DisplayAlert("Upload Failed",
                        "The database could not be uploaded.", "OK");
                    break;
            }
        }
        finally
        {
            if (button != null) button.IsEnabled = true;
        }
    }

    private async Task PrintDatabaseContents()
    {
        try
        {
            var trees = await _dbService.GetAllTreeDataAsync();
            var plots = await _dbService.GetAllPlotDataAsync();
            var stands = await _dbService.GetAllStandDataAsync();
            var parcels = await _dbService.GetAllParcelDataAsync();
            var users = await _dbService.GetAllUserDataAsync();
            var defects = await _dbService.GetAllDefectDataAsync();

            var output = "═══════════════════════════════════════════\n";
            output += "DATABASE CONTENTS\n";
            output += "═══════════════════════════════════════════\n\n";

            output += $"── user_data ({users.Count} records) ──\n";
            foreach (var u in users)
                output += $"  ID:{u.Id}\n";

            output += $"\n── parcel_data ({parcels.Count} records) ──\n";
            foreach (var p in parcels)
                output += $"  ID:{p.Id} | Acres:{p.Acres}ac\n";

            output += $"\n── stand_data ({stands.Count} records) ──\n";
            foreach (var s in stands)
                output += $"  ID:{s.Id} | ParcelFK:{s.ParcelID} | {s.FvsVariant} | SI:{s.SiteIndex} | {s.Acres}ac\n";

            output += $"\n── plot_data ({plots.Count} records) ──\n";
            foreach (var p in plots)
                output += $"  ID:{p.Id} | StandFK:{p.ParentStandId} | ({p.Latitude:F4},{p.Longitude:F4}) | Elev:{p.elevation}ft\n";

            output += $"\n── tree_data ({trees.Count} records) ──\n";
            foreach (var t in trees)
                output += $"  ID:{t.Id} | PlotFK:{t.parentPlotId} | Species:{t.Species} | DBH:{t.DiameterBreastHeight} | Height: {t.Height}\n";

            output += $"\n── defect_data ({defects.Count} records) ──\n";
            foreach (var d in defects)
            {
                output += $"  ID:{d.Id} | TreeFK:{d.parentTreeId} | {d.Description} | Ht:{d.CalculatedHeight:F1}ft | (B:{d.BaseAngle}°, T:{d.TopAngle}°)\n";
            }

            OutputLabel.Text = output;
        }
        catch (Exception ex)
        {
            OutputLabel.Text = $"Failed to load database contents:\n{ex.Message}";
        }

    }
}
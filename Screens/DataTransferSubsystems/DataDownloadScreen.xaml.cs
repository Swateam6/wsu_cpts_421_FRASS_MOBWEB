using MOBWEB_TEST.sqllite;
using System.Net.Http.Headers;
using System.Text.Json;
using MOBWEB_TEST.Services;
using MOBWEB_TEST.Models;
namespace MOBWEB_TEST.Screens.DataTransferSubsystems;

public partial class DataDownloadScreen : ContentPage
{
    private readonly LocalDbService _dbService = new LocalDbService();
    public DataDownloadScreen()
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
    private async void OnDownloadDataClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        if (button != null) button.IsEnabled = false;
        PackageLabel.Text = "Downloading…";

        try
        {
            var (result, json) = await AuthService.FetchCruisePackageAsync();
            switch (result)
            {
                case AuthService.CruiseFetchResult.Success:
                    await HandlePackageAsync(json!);
                    await PrintDatabaseContents(); // update after download
                    break;
                case AuthService.CruiseFetchResult.NoCruiseAvailable:
                    PackageLabel.Text = "No cruise has been sent yet. Build one in the Cruise Builder on the FRASS website and press Send Data To Phone with this account.";
                    break;
                case AuthService.CruiseFetchResult.NotLoggedIn:
                    PackageLabel.Text = "Your FRASS session has expired. Please log in again.";
                    break;
                case AuthService.CruiseFetchResult.NetworkError:
                    PackageLabel.Text = "Could not reach the FRASS server. Check your connection and try again.";
                    break;
                default:
                    PackageLabel.Text = "The cruise could not be downloaded.";
                    break;
            }
        }
        finally
        {
            if (button != null) button.IsEnabled = true;
        }
    }
    private async Task HandlePackageAsync(string json)
    {
        CruisePackage? pkg;
        try { pkg = JsonSerializer.Deserialize<CruisePackage>(json); }
        catch (JsonException ex) { PackageLabel.Text = $"The cruise could not be read: {ex.Message}"; return; }

        if (pkg == null || pkg.Stands.Count == 0) { PackageLabel.Text = "The cruise package was empty."; return; }
        if (pkg.SchemaVersion != 1) { PackageLabel.Text = $"Unsupported cruise format version {pkg.SchemaVersion}. Update the app."; return; }

        PackageLabel.Text = CruisePackageFormatter.Format(pkg);   // keep the preview

        if (await _dbService.IsPackageLoadedAsync(pkg))
        {
            await AuthService.AckCruisePackageAsync(pkg.PackageId);
            await DisplayAlert("Already Loaded", "This cruise is already on the phone.", "OK");
            return;
        }

        // pressing Download again shouldn't wipe a cruise that is already loaded
        if (pkg.PackageId == await _dbService.GetCurrentPackageIdAsync())
        {
            await AuthService.AckCruisePackageAsync(pkg.PackageId);
            await DisplayAlert("Already Loaded", "This cruise is already on the phone.", "OK");
            return;
        }

        if (await _dbService.HasUnsentCruiseDataAsync())
        {
            bool replace = await DisplayAlert("Unsent Data",
                "This phone has cruise data that hasn't been uploaded. Loading this cruise erases it.",
                "Erase and Load", "Cancel");
            if (!replace) return;
        }

        var (ok, message) = await _dbService.ImportCruisePackageAsync(pkg);
        if (ok)
        {
            // drop in-memory objects built from the old database
            DataService.CurrentParcel = new Parcel();
            DataService.CurrentStand = new Stand();
            DataService.CurrentPlot = new Plot();
            DataService.CurrentTree = new Tree();

            if (!await AuthService.AckCruisePackageAsync(pkg.PackageId))
                message += "\nThe website couldn't be notified; pressing Download again will retry.";
        }
        await DisplayAlert(ok ? "Success" : "Import Failed", message, "OK");
    }

    private async Task PrintDatabaseContents()
    {
        try
        {
            await _dbService.InitAsync();   // runs the column additions before any query touches the new columns

            var trees = await _dbService.GetAllTreeDataAsync();
            var plots = await _dbService.GetAllPlotDataAsync();
            var stands = await _dbService.GetAllStandDataAsync();
            var parcels = await _dbService.GetAllParcelDataAsync();
            var users = await _dbService.GetAllUserDataAsync();
            var defects = await _dbService.GetAllDefectDataAsync();
            var cruises = await _dbService.GetAllCruiseDataAsync();

            var output = "═══════════════════════════════════════════\n";
            output += "DATABASE CONTENTS\n";
            output += "═══════════════════════════════════════════\n\n";

            output += $"── user_data ({users.Count} records) ──\n";
            foreach (var u in users)
                output += $"  ID:{u.Id}\n";

            output += $"── cruise_data ({cruises.Count} records) ──\n";
            foreach (var c in cruises)
                output += $"  {c.CruiseName} | {(c.IsFixedPlot ? "radius" : "BAF")} {c.PlotSize} | minDBH {c.MinDbh}\n";

            output += $"\n── parcel_data ({parcels.Count} records) ──\n";
            foreach (var p in parcels)
                output += $"  ID:{p.Id} | Acres:{p.Acres}ac\n";

            output += $"\n── stand_data ({stands.Count} records) ──\n";
            foreach (var s in stands)
                output += $"  ID:{s.Id} | {s.StandName} | ParcelFK:{s.ParcelID} | {s.Acres}ac | {s.PlotsPerAcre:0.00}/ac\n";

            output += $"\n── plot_data ({plots.Count} records) ──\n";
            foreach (var p in plots)
                output += $"  ID:{p.Id} | StandFK:{p.ParentStandId} | Plot {p.PlotNumber} | ({p.Latitude:F4},{p.Longitude:F4}) | size:{p.size}\n";

            output += $"\n── tree_data ({trees.Count} records) ──\n";
            foreach (var t in trees)
                output += $"  ID:{t.Id} | PlotFK:{t.parentPlotId} | Species:{t.Species} | DBH:{t.DiameterBreastHeight} | Height: {t.Height}\n";

            output += $"\n── defect_data ({defects.Count} records) ──\n";
            foreach (var d in defects)
            {
                output += $"  ID:{d.Id} | TreeFK:{d.parentTreeId} | {d.Description} | Ht:{d.CalculatedHeight:F1}ft\n";
            }

            OutputLabel.Text = output;
        }
        catch (Exception ex)
        {
            OutputLabel.Text = $"Failed to load database contents:\n{ex.Message}";
        }

    }
}
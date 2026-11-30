using MOBWEB_TEST.sqllite;
using System.Net.Http.Headers;
using System.Text.Json;
using MOBWEB_TEST.Services;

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
                    ShowPackage(json!);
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

    private void ShowPackage(string json)
    {
        try
        {
            var pkg = JsonSerializer.Deserialize<CruisePackage>(json);
            if (pkg == null || pkg.Stands.Count == 0)
            {
                PackageLabel.Text = "The cruise package was empty.";
                return;
            }
            if (pkg.SchemaVersion != 1)
            {
                PackageLabel.Text = $"This cruise uses format version {pkg.SchemaVersion}, which this version of the app can't read. Update the app.";
                return;
            }
            PackageLabel.Text = CruisePackageFormatter.Format(pkg);
        }
        catch (JsonException ex)
        {
            PackageLabel.Text = $"The cruise could not be read: {ex.Message}";
        }
    }
}
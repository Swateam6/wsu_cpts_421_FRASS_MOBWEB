using System.Runtime.CompilerServices;
using MOBWEB_TEST.sqllite;


namespace MOBWEB_TEST.Screens;


public partial class HomeScreen : ContentPage
{
	private readonly LocalDbService _dbService = new LocalDbService();
	public HomeScreen()
	{
		InitializeComponent();
	}
	private async void OnEntryClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///EntryScreen");
	}

	private async void OnSubmitClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///DataUploadScreen");
    }

	private async void OnProfileClicked(object? sender, EventArgs e) 
	{
		await Shell.Current.GoToAsync("///ProfileScreen");
    }

	private async void OnDataEntryClicked(object? sender, EventArgs e)
	{
        try
        {
            string dbPath = _dbService.GetCurrentDatabasePath();

            // 1. Check if the database file exists
            if (!File.Exists(dbPath))
            {
                await DisplayAlert("Database Missing", "No cruise database found. Please import or download a cruise before starting.", "OK");
                return;
            }

            // 2. Check if there are any pre-seeded stands
            var stands = await _dbService.GetAllStandDataAsync();
            if (stands == null || stands.Count == 0)
            {
                await DisplayAlert("Database Empty", "The database contains no stands or plots to cruise.", "OK");
                return;
            }

            // Database is seeded and ready — proceed to Stand Entry
            await Shell.Current.GoToAsync("///StandEntryData"); //[cite: 8]
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not verify database: {ex.Message}", "OK");
        }
    }
    

	private async void OnDatabaseTestClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///DatabaseTestScreen");
	}
	private async void OnGeolocationDemoClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("LocationDemo");
    }
}
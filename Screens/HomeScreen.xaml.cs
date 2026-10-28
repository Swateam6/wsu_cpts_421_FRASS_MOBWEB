using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace MOBWEB_TEST.Screens;

public partial class HomeScreen : ContentPage
{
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

	private async void OnDataEntryClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///StandEntryData");
    }

	private async void OnDatabaseTestClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///DatabaseTestScreen");
	}
}
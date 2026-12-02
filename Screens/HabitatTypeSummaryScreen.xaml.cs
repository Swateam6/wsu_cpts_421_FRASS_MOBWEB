using FRASS.HabitatTyping.Catalog;
using FRASS.HabitatTyping.FieldWorkflow;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens;

/// <summary>
/// Stand closeout: summarizes the plot habitat types and records the
/// cruiser-confirmed stand habitat type, which may be any catalog type.
/// </summary>
public partial class HabitatTypeSummaryScreen : ContentPage
{
    // Habitat images are bundled as MauiAssets with this logical-name prefix (see MOBWEB_TEST.csproj).
    private const string HabitatAssetPrefix = "habitat_";

    private string? _habitatTypeImageSource;
    private string? _plantImageSource;

    public HabitatTypeSummaryScreen()
    {
        InitializeComponent();
        HelpTextLabel.Text = HabitatTypeHelpText.StandCloseout;
        HabitatTypePicker.ItemsSource = FvsHabitatCatalog_IE.All.ToList();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        var stand = DataService.CurrentStand;
        var plots = stand.PlotList;

        StandHabitatSummary summary;
        try
        {
            summary = HabitatTypeFieldWorkflow.SummarizeStand(
                plots.Select(plot => plot.HabitatRecord).OfType<PlotHabitatRecord>(),
                plots.Count);
        }
        catch (ArgumentException exception)
        {
            await DisplayAlert("Unable to summarize plots", exception.Message, "OK");
            return;
        }

        DisplaySummary(summary);

        // Preselect the confirmed stand type, else the most prevalent plot type when there is no tie.
        var selection = stand.HabitatSelection;
        FieldNotesEditor.Text = selection?.FieldNotes ?? string.Empty;
        DisplayConfirmedSelection(selection);

        HabitatTypePicker.SelectedItem = selection?.HabitatType
            ?? (summary.MostPrevalent.Count == 1 ? summary.MostPrevalent[0].HabitatType : null);
        if (HabitatTypePicker.SelectedItem is null)
            ClearHabitatTypeSelection();
    }

    private void DisplaySummary(StandHabitatSummary summary)
    {
        MostPrevalentLabel.Text = summary.MostPrevalent.Count > 0
            ? string.Join(Environment.NewLine, summary.MostPrevalent.Select(Describe))
            : "None";
        HighestCodeLabel.Text = summary.HighestFvsCode is { } highest ? Describe(highest) : "None";
        PlotCountsLabel.Text = $"{summary.ClassifiedPlots} classified, {summary.UnclassifiedPlots} unclassified";
        DistributionLabel.Text = summary.Distribution.Count > 0
            ? string.Join(Environment.NewLine, summary.Distribution.Select(Describe))
            : "No plot habitat types recorded yet.";
    }

    private static string Describe(HabitatTypePlotCount count) =>
        $"{count.HabitatType.DisplayName}: {count.PlotCount} plot{(count.PlotCount == 1 ? "" : "s")}";

    private async void OnHabitatTypeSelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateConfirmButton();

        if (HabitatTypePicker.SelectedItem is not FvsHabitatType habitatType)
        {
            ClearHabitatTypeSelection();
            return;
        }

        IndicatorSpeciesLabel.Text = $"{habitatType.IndicatorCommon} ({habitatType.IndicatorLatin})";

        // Not every catalog code has bundled images; hide the frame when the file is missing.
        var habitatImage = await ExistingImageOrNull(habitatType.HabitatImage);
        var plantImage = await ExistingImageOrNull(habitatType.PlantImage);

        // Ignore a stale result if the selection changed while checking assets.
        if (!ReferenceEquals(HabitatTypePicker.SelectedItem, habitatType))
            return;

        _habitatTypeImageSource = habitatImage;
        HabitatTypeImage.Source = habitatImage;
        HabitatTypeImageContainer.IsVisible = habitatImage is not null;

        _plantImageSource = plantImage;
        PlantImage.Source = plantImage;
        PlantImageContainer.IsVisible = plantImage is not null;
    }

    private void OnFieldNotesTextChanged(object? sender, TextChangedEventArgs e) => UpdateConfirmButton();

    // Field notes are required to confirm a stand type (enforced by HabitatTypeFieldWorkflow.ConfirmStand).
    private void UpdateConfirmButton() =>
        ConfirmButton.IsEnabled = HabitatTypePicker.SelectedItem is FvsHabitatType
            && !string.IsNullOrWhiteSpace(FieldNotesEditor.Text);

    private void OnConfirmClicked(object? sender, EventArgs e)
    {
        if (HabitatTypePicker.SelectedItem is not FvsHabitatType habitatType)
            return;

        // Stored on the in-memory stand; SQLite sync is not yet implemented.
        var selection = HabitatTypeFieldWorkflow.ConfirmStand(habitatType, FieldNotesEditor.Text);
        DataService.CurrentStand.HabitatSelection = selection;
        DisplayConfirmedSelection(selection);
    }

    private void DisplayConfirmedSelection(StandHabitatSelection? selection)
    {
        ConfirmedLabel.Text = selection is null
            ? "Stand habitat type not yet confirmed."
            : $"Confirmed: {selection.HabitatType.DisplayName}";
    }

    private void ClearHabitatTypeSelection()
    {
        IndicatorSpeciesLabel.Text = "No habitat type selected";

        _habitatTypeImageSource = null;
        HabitatTypeImage.Source = null;
        HabitatTypeImageContainer.IsVisible = false;

        _plantImageSource = null;
        PlantImage.Source = null;
        PlantImageContainer.IsVisible = false;
    }

    private async void OnHabitatTypeImageTapped(object? sender, TappedEventArgs e)
    {
        await OpenImageExternallyAsync(_habitatTypeImageSource);
    }

    private async void OnPlantImageTapped(object? sender, TappedEventArgs e)
    {
        await OpenImageExternallyAsync(_plantImageSource);
    }

    private async void OnAddHabitatPhotosClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("HabitatTypeOverrideScreen");
    }

    private static async Task<string?> ExistingImageOrNull(string imageName)
    {
        try
        {
            return await FileSystem.AppPackageFileExistsAsync(HabitatAssetPrefix + imageName)
                ? imageName
                : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private async Task OpenImageExternallyAsync(string? imageSource)
    {
        if (string.IsNullOrWhiteSpace(imageSource))
            return;

        try
        {
            var cachedImagePath = Path.Combine(FileSystem.CacheDirectory, imageSource);

            if (!File.Exists(cachedImagePath))
            {
                await using var source = await FileSystem.OpenAppPackageFileAsync(
                    HabitatAssetPrefix + imageSource);
                await using var destination = File.Create(cachedImagePath);
                await source.CopyToAsync(destination);
            }

            await Launcher.Default.OpenAsync(new OpenFileRequest(
                "Open habitat image",
                new ReadOnlyFile(cachedImagePath)));
        }
        catch (Exception exception) when (exception is IOException or FeatureNotSupportedException)
        {
            await DisplayAlert(
                "Unable to open image",
                $"The habitat image could not be opened: {exception.Message}",
                "OK");
        }
    }
}

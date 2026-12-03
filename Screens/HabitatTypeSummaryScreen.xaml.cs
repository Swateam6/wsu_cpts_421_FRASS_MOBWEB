using FRASS.HabitatTyping.Catalog;
using FRASS.HabitatTyping.FieldWorkflow;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens;

/// <summary>
/// Stand closeout: summarizes the plot habitat types and records the
/// cruiser-confirmed stand habitat type, which may be any catalog type,
/// with overstory and understory photos of the stand.
/// </summary>
public partial class HabitatTypeSummaryScreen : ContentPage
{
    private string? _habitatTypeImageSource;
    private string? _plantImageSource;
    private bool _selectionLoaded;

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
        LoadStandPhotos();

        // Seed the selection once: appearing again (e.g. after the photo viewer closes)
        // must not discard an unconfirmed choice or field notes.
        if (_selectionLoaded)
            return;
        _selectionLoaded = true;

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
        if (HabitatTypePicker.SelectedItem is not FvsHabitatType habitatType)
        {
            ClearHabitatTypeSelection();
            return;
        }

        ConfirmButton.IsEnabled = true;
        IndicatorSpeciesLabel.Text = $"{habitatType.IndicatorCommon} ({habitatType.IndicatorLatin})";
        IndicatorContainer.IsVisible = true;

        // Not every catalog code has bundled images; hide the frame when the file is missing.
        var habitatImage = await HabitatImageAssets.FindAsync(habitatType.HabitatImage);
        var plantImage = await HabitatImageAssets.FindAsync(habitatType.PlantImage);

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

    private void OnConfirmClicked(object? sender, EventArgs e)
    {
        if (HabitatTypePicker.SelectedItem is not FvsHabitatType habitatType)
            return;

        // Held in DataService; written to SQLite at stand closeout.
        var selection = DataService.SetStandHabitat(habitatType, FieldNotesEditor.Text);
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
        ConfirmButton.IsEnabled = false;
        IndicatorContainer.IsVisible = false;
        IndicatorSpeciesLabel.Text = string.Empty;

        _habitatTypeImageSource = null;
        HabitatTypeImage.Source = null;
        HabitatTypeImageContainer.IsVisible = false;

        _plantImageSource = null;
        PlantImage.Source = null;
        PlantImageContainer.IsVisible = false;
    }

    private async void OnHabitatTypeImageTapped(object? sender, TappedEventArgs e) =>
        await HabitatImageAssets.OpenExternallyAsync(_habitatTypeImageSource, this);

    private async void OnPlantImageTapped(object? sender, TappedEventArgs e) =>
        await HabitatImageAssets.OpenExternallyAsync(_plantImageSource, this);

    // ---- Stand photos (stored per stand; see HabitatPhotos) ----

    private void LoadStandPhotos()
    {
        HabitatPhotos.LoadPhoto(GetPhotoPath(HabitatPhotos.OverstorySlot), OverstoryPhoto, OverstoryPhotoPlaceholder);
        HabitatPhotos.LoadPhoto(GetPhotoPath(HabitatPhotos.UnderstorySlot), UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    private async void OnOverstoryPhotoTapped(object? sender, TappedEventArgs e) =>
        await HabitatPhotos.HandleSlotTappedAsync(
            this, HabitatPhotos.OverstorySlot, GetPhotoPath(HabitatPhotos.OverstorySlot), OverstoryPhoto, OverstoryPhotoPlaceholder);

    private async void OnUnderstoryPhotoTapped(object? sender, TappedEventArgs e) =>
        await HabitatPhotos.HandleSlotTappedAsync(
            this, HabitatPhotos.UnderstorySlot, GetPhotoPath(HabitatPhotos.UnderstorySlot), UnderstoryPhoto, UnderstoryPhotoPlaceholder);

    private static string GetPhotoPath(string slotName) =>
        HabitatPhotos.GetStandPhotoPath(DataService.CurrentStand.StandId, slotName);
}

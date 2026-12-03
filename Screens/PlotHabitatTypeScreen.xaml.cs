using MOBWEB_TEST.Models;
using FRASS.HabitatTyping.Catalog;
using FRASS.HabitatTyping.FieldWorkflow;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens;

public partial class PlotHabitatTypeScreen : ContentPage
{
    private List<Plot> _plots = [];
    private string? _habitatTypeImageSource;
    private string? _plantImageSource;
    private bool _plotsLoaded;

    public PlotHabitatTypeScreen()
    {
        InitializeComponent();
        HelpTextLabel.Text = HabitatTypeHelpText.PlotSelection;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Appearing again (e.g. after the photo viewer closes) must not reset the screen:
        // re-setting the same SelectedIndex raises no SelectedIndexChanged, so the cleared
        // details would never reload, and an unconfirmed choice or field notes would be lost.
        if (_plotsLoaded)
        {
            LoadPlotPhotos();
            return;
        }
        _plotsLoaded = true;

        // Plots of the stand currently being cruised (in memory, not the SQLite database).
        _plots = DataService.CurrentStand?.PlotList?.ToList() ?? [];
        PlotPicker.ItemsSource = _plots
            .Select(plot => $"Plot {plot.PlotNumber} ({plot.Latitude:F4}, {plot.Longitude:F4})")
            .ToList();

        ClearPlotDetails();

        // Open on the plot being cruised; raises SelectedIndexChanged, which loads its details.
        // -1 (no selection) when the current plot is not in the stand's list.
        PlotPicker.SelectedIndex = _plots.IndexOf(DataService.CurrentPlot);
    }

    private void OnPlotSelectedIndexChanged(object? sender, EventArgs e)
    {
        var index = PlotPicker.SelectedIndex;
        if (index < 0 || index >= _plots.Count)
        {
            ClearPlotDetails();
            return;
        }

        var species = (_plots[index].TreeList ?? [])
            .Select(tree => tree.Species?.Trim())
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code!.ToUpperInvariant())
            .Distinct()
            .OrderBy(code => code)
            .ToList();

        OverstorySpeciesLabel.Text = species.Count > 0
            ? string.Join(", ", species)
            : "No species recorded";

        var habitatTypes = HabitatTypeService.GetPossibleHabitatTypes(species);
        HabitatTypePicker.ItemsSource = habitatTypes.ToList();
        HabitatTypePicker.IsEnabled = habitatTypes.Count > 0;
        NoHabitatTypesLabel.IsVisible = habitatTypes.Count == 0;

        PlotDetailsContainer.IsVisible = true;
        LoadPlotPhotos();

        var record = _plots[index].HabitatRecord;
        FieldNotesEditor.Text = record?.FieldNotes ?? string.Empty;
        DisplayRecordedHabitat(record);

        // Preselect the plot's recorded type, else the pure overstory (series base) type, e.g. ABGR (500).
        // Setting SelectedItem raises SelectedIndexChanged, which shows the details.
        HabitatTypePicker.SelectedItem =
            habitatTypes.FirstOrDefault(type => type == record?.HabitatType)
            ?? habitatTypes.FirstOrDefault(type => type.IsSeriesBase);
        if (HabitatTypePicker.SelectedItem is null)
            ClearHabitatTypeSelection();
    }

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
        if (SelectedPlot is not Plot plot || HabitatTypePicker.SelectedItem is not FvsHabitatType habitatType)
            return;

        // Held in DataService; written to SQLite at stand closeout.
        var record = DataService.SetPlotHabitat(plot, habitatType, FieldNotesEditor.Text);
        DisplayRecordedHabitat(record);
    }

    private void DisplayRecordedHabitat(PlotHabitatRecord? record)
    {
        RecordedHabitatLabel.Text = record is null
            ? "No habitat type recorded for this plot."
            : $"Recorded: {record.HabitatType.DisplayName}";
    }

    private async void OnHabitatTypeImageTapped(object? sender, TappedEventArgs e) =>
        await HabitatImageAssets.OpenExternallyAsync(_habitatTypeImageSource, this);

    private async void OnPlantImageTapped(object? sender, TappedEventArgs e) =>
        await HabitatImageAssets.OpenExternallyAsync(_plantImageSource, this);

    private void ClearPlotDetails()
    {
        PlotDetailsContainer.IsVisible = false;
        OverstorySpeciesLabel.Text = "No species recorded";
        HabitatTypePicker.ItemsSource = null;
        HabitatTypePicker.SelectedItem = null;
        NoHabitatTypesLabel.IsVisible = false;
        FieldNotesEditor.Text = string.Empty;
        RecordedHabitatLabel.Text = string.Empty;
        ClearHabitatTypeSelection();
        HabitatPhotos.LoadPhoto(null, OverstoryPhoto, OverstoryPhotoPlaceholder);
        HabitatPhotos.LoadPhoto(null, UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    // ---- Plot photos (stored per plot; see HabitatPhotos) ----

    private Plot? SelectedPlot =>
        PlotPicker.SelectedIndex >= 0 && PlotPicker.SelectedIndex < _plots.Count
            ? _plots[PlotPicker.SelectedIndex]
            : null;

    private void LoadPlotPhotos()
    {
        var plot = SelectedPlot;
        HabitatPhotos.LoadPhoto(plot is null ? null : GetPhotoPath(plot, HabitatPhotos.OverstorySlot), OverstoryPhoto, OverstoryPhotoPlaceholder);
        HabitatPhotos.LoadPhoto(plot is null ? null : GetPhotoPath(plot, HabitatPhotos.UnderstorySlot), UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    private async void OnOverstoryPhotoTapped(object? sender, TappedEventArgs e)
    {
        await HandlePhotoSlotTappedAsync(HabitatPhotos.OverstorySlot, OverstoryPhoto, OverstoryPhotoPlaceholder);
    }

    private async void OnUnderstoryPhotoTapped(object? sender, TappedEventArgs e)
    {
        await HandlePhotoSlotTappedAsync(HabitatPhotos.UnderstorySlot, UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    private async Task HandlePhotoSlotTappedAsync(string slotName, Image image, Label placeholder)
    {
        if (SelectedPlot is not Plot plot)
            return;

        await HabitatPhotos.HandleSlotTappedAsync(this, slotName, GetPhotoPath(plot, slotName), image, placeholder);
    }

    private static string GetPhotoPath(Plot plot, string slotName) =>
        HabitatPhotos.GetPlotPhotoPath(plot.standNumber, plot.PlotNumber, slotName);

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
}

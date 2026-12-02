using MOBWEB_TEST.Models;
using FRASS.HabitatTyping.Catalog;
using FRASS.HabitatTyping.FieldWorkflow;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens;

public partial class PlotHabitatTypeScreen : ContentPage
{
    private const string OverstorySlot = "Overstory";
    private const string UnderstorySlot = "Understory";

    private List<Plot> _plots = [];
    private string? _habitatTypeImageSource;
    private string? _plantImageSource;

    public PlotHabitatTypeScreen()
    {
        InitializeComponent();
        HelpTextLabel.Text = HabitatTypeHelpText.PlotSelection;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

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
        LoadPhoto(null, OverstoryPhoto, OverstoryPhotoPlaceholder);
        LoadPhoto(null, UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    // ---- Plot photos (ported from HabitatTypeOverrideScreen, stored per plot) ----

    private Plot? SelectedPlot =>
        PlotPicker.SelectedIndex >= 0 && PlotPicker.SelectedIndex < _plots.Count
            ? _plots[PlotPicker.SelectedIndex]
            : null;

    private void LoadPlotPhotos()
    {
        var plot = SelectedPlot;
        LoadPhoto(plot is null ? null : GetPhotoPath(plot, OverstorySlot), OverstoryPhoto, OverstoryPhotoPlaceholder);
        LoadPhoto(plot is null ? null : GetPhotoPath(plot, UnderstorySlot), UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    private async void OnOverstoryPhotoTapped(object? sender, TappedEventArgs e)
    {
        await HandlePhotoSlotTappedAsync(OverstorySlot, OverstoryPhoto, OverstoryPhotoPlaceholder);
    }

    private async void OnUnderstoryPhotoTapped(object? sender, TappedEventArgs e)
    {
        await HandlePhotoSlotTappedAsync(UnderstorySlot, UnderstoryPhoto, UnderstoryPhotoPlaceholder);
    }

    private async Task HandlePhotoSlotTappedAsync(string slotName, Image image, Label placeholder)
    {
        if (SelectedPlot is not Plot plot)
            return;

        var photoPath = GetPhotoPath(plot, slotName);

        // An existing photo opens the viewer, which supports retake and discard.
        if (File.Exists(photoPath))
        {
            await Navigation.PushModalAsync(new HabitatTypePhotoViewerScreen(
                slotName,
                photoPath,
                updatedPhotoPath => CommitPhotoChangeAsync(photoPath, updatedPhotoPath, image, placeholder)));
            return;
        }

        if (!MediaPicker.Default.IsCaptureSupported)
        {
            await DisplayAlert("Camera unavailable", "This device does not support taking photos.", "OK");
            return;
        }

        try
        {
            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo is null)
                return;

            await using (var source = await photo.OpenReadAsync())
            await using (var destination = File.Create(photoPath))
            {
                await source.CopyToAsync(destination);
            }

            LoadPhoto(photoPath, image, placeholder);
        }
        catch (PermissionException exception)
        {
            await DisplayAlert(
                "Camera permission required",
                $"Camera access is required to capture the {slotName.ToLowerInvariant()} photo: {exception.Message}",
                "OK");
        }
        catch (FeatureNotSupportedException exception)
        {
            await DisplayAlert(
                "Camera unavailable",
                $"The {slotName.ToLowerInvariant()} photo could not be captured: {exception.Message}",
                "OK");
        }
        catch (IOException exception)
        {
            await DisplayAlert(
                "Unable to save photo",
                $"The {slotName.ToLowerInvariant()} photo could not be saved: {exception.Message}",
                "OK");
        }
    }

    private static Task CommitPhotoChangeAsync(
        string currentPhotoPath,
        string? updatedPhotoPath,
        Image image,
        Label placeholder)
    {
        if (updatedPhotoPath is null)
        {
            // Discarded in the viewer.
            if (File.Exists(currentPhotoPath))
                File.Delete(currentPhotoPath);
        }
        else if (!PathsEqual(updatedPhotoPath, currentPhotoPath))
        {
            // Retaken in the viewer: the new photo replaces the old one.
            File.Move(updatedPhotoPath, currentPhotoPath, overwrite: true);
        }

        LoadPhoto(currentPhotoPath, image, placeholder);
        return Task.CompletedTask;
    }

    private static void LoadPhoto(string? photoPath, Image image, Label placeholder)
    {
        var hasPhoto = photoPath is not null && File.Exists(photoPath);

        // Load from a stream so a replaced file at the same path is not served from the image cache.
        image.Source = hasPhoto
            ? ImageSource.FromStream(() => File.OpenRead(photoPath!))
            : null;
        image.IsVisible = hasPhoto;
        placeholder.IsVisible = !hasPhoto;
    }

    private static string GetPhotoPath(Plot plot, string slotName) =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            $"habitat-stand{plot.standNumber}-plot{plot.PlotNumber}-{slotName.ToLowerInvariant()}.jpg");

    private static bool PathsEqual(string firstPath, string secondPath) =>
        string.Equals(
            Path.GetFullPath(firstPath),
            Path.GetFullPath(secondPath),
            StringComparison.OrdinalIgnoreCase);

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

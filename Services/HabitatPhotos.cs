using MOBWEB_TEST.Screens;

namespace MOBWEB_TEST.Services;

/// <summary>
/// Overstory/understory habitat photos, shared by the plot habitat type and habitat type summary screens.
/// Photos are files in the app data directory; they are not yet tracked by DataService or the local database.
/// </summary>
public static class HabitatPhotos
{
    public const string OverstorySlot = "Overstory";
    public const string UnderstorySlot = "Understory";

    /// <summary>Path of a plot's photo for <paramref name="slotName"/>.</summary>
    public static string GetPlotPhotoPath(int standNumber, int plotNumber, string slotName) =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            $"habitat-stand{standNumber}-plot{plotNumber}-{slotName.ToLowerInvariant()}.jpg");

    /// <summary>Path of a stand's photo for <paramref name="slotName"/>.</summary>
    public static string GetStandPhotoPath(int standNumber, string slotName) =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            $"habitat-stand{standNumber}-{slotName.ToLowerInvariant()}.jpg");

    /// <summary>
    /// Handles a tap on a photo slot: opens the viewer (retake / discard) when a photo exists,
    /// otherwise captures a new photo to <paramref name="photoPath"/>.
    /// </summary>
    public static async Task HandleSlotTappedAsync(
        Page page,
        string slotName,
        string photoPath,
        Image image,
        Label placeholder)
    {
        // An existing photo opens the viewer, which supports retake and discard.
        if (File.Exists(photoPath))
        {
            await page.Navigation.PushModalAsync(new HabitatTypePhotoViewerScreen(
                slotName,
                photoPath,
                updatedPhotoPath => CommitPhotoChangeAsync(photoPath, updatedPhotoPath, image, placeholder)));
            return;
        }

        if (!MediaPicker.Default.IsCaptureSupported)
        {
            await page.DisplayAlert("Camera unavailable", "This device does not support taking photos.", "OK");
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
            await page.DisplayAlert(
                "Camera permission required",
                $"Camera access is required to capture the {slotName.ToLowerInvariant()} photo: {exception.Message}",
                "OK");
        }
        catch (FeatureNotSupportedException exception)
        {
            await page.DisplayAlert(
                "Camera unavailable",
                $"The {slotName.ToLowerInvariant()} photo could not be captured: {exception.Message}",
                "OK");
        }
        catch (IOException exception)
        {
            await page.DisplayAlert(
                "Unable to save photo",
                $"The {slotName.ToLowerInvariant()} photo could not be saved: {exception.Message}",
                "OK");
        }
    }

    /// <summary>Shows the photo at <paramref name="photoPath"/>, or the placeholder when there is none.</summary>
    public static void LoadPhoto(string? photoPath, Image image, Label placeholder)
    {
        var hasPhoto = photoPath is not null && File.Exists(photoPath);

        // Load from a stream so a replaced file at the same path is not served from the image cache.
        image.Source = hasPhoto
            ? ImageSource.FromStream(() => File.OpenRead(photoPath!))
            : null;
        image.IsVisible = hasPhoto;
        placeholder.IsVisible = !hasPhoto;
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

    private static bool PathsEqual(string firstPath, string secondPath) =>
        string.Equals(
            Path.GetFullPath(firstPath),
            Path.GetFullPath(secondPath),
            StringComparison.OrdinalIgnoreCase);
}

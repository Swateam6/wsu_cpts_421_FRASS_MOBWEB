namespace MOBWEB_TEST.Screens;

public partial class HabitatTypePhotoViewerScreen : ContentPage
{
    private readonly string originalPhotoPath;
    private readonly Func<string?, Task> onPhotoChanged;
    private string? currentPhotoPath;

    public HabitatTypePhotoViewerScreen(
        string slotName,
        string photoPath,
        Func<string?, Task> onPhotoChanged)
    {
        InitializeComponent();
        originalPhotoPath = photoPath;
        currentPhotoPath = photoPath;
        this.onPhotoChanged = onPhotoChanged;
        TitleLabel.Text = $"{slotName} Photo";
        PhotoImage.Source = ImageSource.FromFile(photoPath);
    }

    private async void OnRetakeClicked(object? sender, EventArgs e)
    {
        if (!MediaPicker.Default.IsCaptureSupported)
        {
            await DisplayAlert(
                "Camera unavailable",
                "This device does not support taking photos.",
                "OK");
            return;
        }

        try
        {
            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo is null)
                return;

            var retakePath = Path.Combine(
                FileSystem.AppDataDirectory,
                $"habitat-retake-{Guid.NewGuid():N}.jpg");

            await using var source = await photo.OpenReadAsync();
            await using var destination = File.Create(retakePath);
            await source.CopyToAsync(destination);

            currentPhotoPath = retakePath;
            PhotoImage.Source = ImageSource.FromFile(retakePath);
        }
        catch (PermissionException exception)
        {
            await DisplayAlert(
                "Camera permission required",
                $"Camera access is required to retake this photo: {exception.Message}",
                "OK");
        }
        catch (FeatureNotSupportedException exception)
        {
            await DisplayAlert(
                "Camera unavailable",
                $"The photo could not be retaken: {exception.Message}",
                "OK");
        }
        catch (IOException exception)
        {
            await DisplayAlert(
                "Unable to save photo",
                $"The retaken photo could not be saved: {exception.Message}",
                "OK");
        }
    }

    private async void OnDiscardClicked(object? sender, EventArgs e)
    {
        if (currentPhotoPath is null)
            return;

        try
        {
            File.Delete(currentPhotoPath);

            if (PathsEqual(currentPhotoPath, originalPhotoPath))
            {
                currentPhotoPath = null;
                await CompleteAsync();
                return;
            }

            currentPhotoPath = originalPhotoPath;
            PhotoImage.Source = ImageSource.FromFile(originalPhotoPath);
        }
        catch (IOException exception)
        {
            await DisplayAlert(
                "Unable to discard photo",
                $"The photo could not be deleted: {exception.Message}",
                "OK");
        }
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        await CompleteAsync();
    }

    private async Task CompleteAsync()
    {
        await onPhotoChanged(currentPhotoPath);
        await Navigation.PopModalAsync();
    }

    private static bool PathsEqual(string firstPath, string secondPath) =>
        string.Equals(
            Path.GetFullPath(firstPath),
            Path.GetFullPath(secondPath),
            StringComparison.OrdinalIgnoreCase);
}

namespace MOBWEB_TEST.Screens;

public partial class HabitatTypeOverrideScreen : ContentPage
{
    private const string OverstoryFileName = "habitat-overstory.jpg";
    private const string UnderstoryFileName = "habitat-understory.jpg";

    public HabitatTypeOverrideScreen()
    {
        InitializeComponent();
        LoadPhoto(OverstoryFileName, OverstoryImage, OverstoryPlaceholder);
        LoadPhoto(UnderstoryFileName, UnderstoryImage, UnderstoryPlaceholder);
    }

    private async void OnOverstoryTapped(object? sender, TappedEventArgs e)
    {
        await HandlePhotoSlotTappedAsync(
            "Overstory",
            OverstoryFileName,
            OverstoryImage,
            OverstoryPlaceholder);
    }

    private async void OnUnderstoryTapped(object? sender, TappedEventArgs e)
    {
        await HandlePhotoSlotTappedAsync(
            "Understory",
            UnderstoryFileName,
            UnderstoryImage,
            UnderstoryPlaceholder);
    }

    private async Task HandlePhotoSlotTappedAsync(
        string slotName,
        string fileName,
        Image image,
        Label placeholder)
    {
        var photoPath = GetPhotoPath(fileName);
        if (File.Exists(photoPath))
        {
            await Navigation.PushModalAsync(new HabitatTypePhotoViewerScreen(
                slotName,
                photoPath));
            return;
        }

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

            await using var source = await photo.OpenReadAsync();
            await using var destination = File.Create(photoPath);
            await source.CopyToAsync(destination);
            LoadPhoto(fileName, image, placeholder);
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

    private static void LoadPhoto(string fileName, Image image, Label placeholder)
    {
        var photoPath = GetPhotoPath(fileName);
        var hasPhoto = File.Exists(photoPath);
        image.Source = hasPhoto ? ImageSource.FromFile(photoPath) : null;
        image.IsVisible = hasPhoto;
        placeholder.IsVisible = !hasPhoto;
    }

    private static string GetPhotoPath(string fileName) =>
        Path.Combine(FileSystem.AppDataDirectory, fileName);
}

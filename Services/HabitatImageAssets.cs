namespace MOBWEB_TEST.Services;

/// <summary>
/// Bundled habitat reference images (Resources/Images/HabitatTypes/IE), shared by the habitat screens.
/// </summary>
public static class HabitatImageAssets
{
    // Must match the MauiAsset LogicalName prefix in MOBWEB_TEST.csproj.
    private const string AssetPrefix = "habitat_";

    /// <summary>
    /// Returns <paramref name="imageName"/> when the image is bundled, otherwise null.
    /// Not every catalog type has images.
    /// </summary>
    public static async Task<string?> FindAsync(string imageName)
    {
        try
        {
            return await FileSystem.AppPackageFileExistsAsync(AssetPrefix + imageName)
                ? imageName
                : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Opens a bundled image in the device's image viewer. Does nothing when
    /// <paramref name="imageName"/> is empty; shows an alert on <paramref name="page"/> if it fails.
    /// </summary>
    public static async Task OpenExternallyAsync(string? imageName, Page page)
    {
        if (string.IsNullOrWhiteSpace(imageName))
            return;

        try
        {
            // The viewer needs a real file, so copy the packaged asset to the cache once.
            var cachedImagePath = Path.Combine(FileSystem.CacheDirectory, imageName);

            if (!File.Exists(cachedImagePath))
            {
                await using var source = await FileSystem.OpenAppPackageFileAsync(AssetPrefix + imageName);
                await using var destination = File.Create(cachedImagePath);
                await source.CopyToAsync(destination);
            }

            await Launcher.Default.OpenAsync(new OpenFileRequest(
                "Open habitat image",
                new ReadOnlyFile(cachedImagePath)));
        }
        catch (Exception exception) when (exception is IOException or FeatureNotSupportedException)
        {
            await page.DisplayAlert(
                "Unable to open image",
                $"The habitat image could not be opened: {exception.Message}",
                "OK");
        }
    }
}

using MOBWEB_TEST.Services;
using MOBWEB_TEST.Models.Habitats.Fvs;

namespace MOBWEB_TEST.Screens;

public partial class HabitatTypeSummaryScreen : ContentPage
{
    private static readonly IReadOnlyDictionary<string, string> HabitatTypeImages =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["PIPO/AGSP"] = "pipo_agsp_130_habtyp.webp",
            ["PIPO/FEID"] = "pipo_feid_140_habtyp.webp",
            ["PIPO/PHMA"] = "pipo_phma_190_habtyp.webp",
            ["PIPO/PITR"] = "pipo_pitr_160_habtyp.webp",
            ["PIPO/PRVI"] = "pipo_prvi_180_habtyp.webp",
            ["PIPO/PUTR"] = "pipo_putr_160_habtyp.webp",
            ["PIPO/SYAL"] = "pipo_syal_170_habtyp.webp",
            ["PSME/PHMA"] = "psme_phma_260_habtyp.webp",
            ["PSME/SYAL"] = "psme_syal_310_habtyp.webp",
            ["PSME/CARU"] = "psme_caru_320_habtyp.webp",
            ["PSME/CELE"] = "psme_ceve_270_habtyp.webp",
            ["PSME/ARUV"] = "psme_aruv_350_habtyp.webp",
            ["ABGR/PHMA"] = "abgr_phma_506_habtyp.webp",
            ["ABGR/CLUN"] = "abgr_clun_520_habtyp.webp",
            ["ABGR/XETE"] = "abgr_xete_510_habtyp.webp",
            ["TSHE/CLUN"] = "tshe_502_habtyp.webp",
            ["THPL/CLUN"] = "thpl_501_habtyp.webp"
        };

    private static readonly IReadOnlyDictionary<string, string> HabitatTypePlantImages =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["PIPO/AGSP"] = "pipo_agsp_130_plant.webp",
            ["PIPO/FEID"] = "pipo_feid_140_plant.webp",
            ["PIPO/PHMA"] = "pipo_phma_190_plant.webp",
            ["PIPO/PITR"] = "pipo_pitr_160_plant.webp",
            ["PIPO/PRVI"] = "pipo_prvi_180_plant.webp",
            ["PIPO/PUTR"] = "pipo_putr_160_plant.webp",
            ["PIPO/SYAL"] = "pipo_syal_170_plant.webp",
            ["PSME/PHMA"] = "psme_phma_260_plant.webp",
            ["PSME/SYAL"] = "psme_syal_310_plant.webp",
            ["PSME/CARU"] = "psme_caru_320_plant.webp",
            ["PSME/ARUV"] = "psme_aruv_350_plant.webp",
            ["ABGR/PHMA"] = "abgr_phma_506_plant.webp",
            ["ABGR/CLUN"] = "abgr_clun_520_plant.webp",
            ["ABGR/XETE"] = "abgr_xete_510_plant.webp",
            ["TSHE/CLUN"] = "tshe_502_plant.webp",
            ["THPL/CLUN"] = "thpl_501_plant.webp"
        };

    private string? habitatTypeImageSource;
    private string? habitatTypePlantImageSource;

    public HabitatTypeSummaryScreen()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshHabitatSummaryAsync();
    }

    private async Task RefreshHabitatSummaryAsync()
    {
        var seenSpecies = HabitatTypeService.SeenSpecies;
        var possibleTypes = HabitatTypeService.PossibleHabitatTypes;

        ObservedSpeciesLabel.Text = seenSpecies.Count > 0
            ? string.Join(", ", seenSpecies.OrderBy(species => species))
            : "No species recorded";

        CandidateTypesLabel.Text = possibleTypes.Count > 0
            ? string.Join(", ", possibleTypes.Select(type => type.Code))
            : "None";

        HabitatTypePicker.ItemsSource = possibleTypes
            .OrderBy(type => type.Code)
            .ToList();

        try
        {
            HabitatTypePicker.SelectedItem = HabitatTypeService.GetCurrentHabitatType();
        }
        catch (InvalidOperationException)
        {
            HabitatTypePicker.SelectedItem = null;
            ClearHabitatTypeSelection();
            await DisplayAlert(
                "No Habitat Type Found",
                "No possible habitat type matches the observed species.",
                "OK");
        }
    }

    private void OnHabitatTypeSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (HabitatTypePicker.SelectedItem is FvsHabitatType habitatType)
            DisplayHabitatType(habitatType);
        else
            ClearHabitatTypeSelection();
    }

    private void DisplayHabitatType(FvsHabitatType habitatType)
    {
        HabitatTypeLabel.Text = habitatType.Code;
        IndicatorSpeciesLabel.Text =
            $"{habitatType.IndicatorCommon} ({habitatType.IndicatorLatin})";
        habitatTypeImageSource = FindHabitatTypeImage(habitatType.Code);
        HabitatTypeImage.Source = habitatTypeImageSource;
        HabitatTypeImageContainer.IsVisible = habitatTypeImageSource is not null;
        habitatTypePlantImageSource = FindHabitatTypePlantImage(habitatType.Code);
        HabitatTypePlantImage.Source = habitatTypePlantImageSource;
        HabitatTypePlantImageContainer.IsVisible = habitatTypePlantImageSource is not null;
    }

    private void ClearHabitatTypeSelection()
    {
        HabitatTypeLabel.Text = "No matching habitat type";
        IndicatorSpeciesLabel.Text = "Add a tree species from the selected habitat variant.";
        habitatTypeImageSource = null;
        HabitatTypeImage.Source = null;
        HabitatTypeImageContainer.IsVisible = false;
        habitatTypePlantImageSource = null;
        HabitatTypePlantImage.Source = null;
        HabitatTypePlantImageContainer.IsVisible = false;
    }

    private static string? FindHabitatTypeImage(string habitatTypeCode)
    {
        return HabitatTypeImages.TryGetValue(habitatTypeCode, out var imageName)
            ? imageName
            : null;
    }

    private static string? FindHabitatTypePlantImage(string habitatTypeCode)
    {
        return HabitatTypePlantImages.TryGetValue(habitatTypeCode, out var imageName)
            ? imageName
            : null;
    }

    private async void OnHabitatTypeImageTapped(object? sender, TappedEventArgs e)
    {
        await OpenImageExternallyAsync(habitatTypeImageSource);
    }

    private async void OnHabitatTypePlantImageTapped(object? sender, TappedEventArgs e)
    {
        await OpenImageExternallyAsync(habitatTypePlantImageSource);
    }

    private async void OnAddHabitatPhotosClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("HabitatTypeOverrideScreen");
    }

    private async Task OpenImageExternallyAsync(string? imageSource)
    {
        if (string.IsNullOrWhiteSpace(imageSource))
            return;

        try
        {
            var cachedImagePath = Path.Combine(
                FileSystem.CacheDirectory,
                imageSource);

            if (!File.Exists(cachedImagePath))
            {
                await using var source = await FileSystem.OpenAppPackageFileAsync(
                    $"habitat_{imageSource}");
                await using var destination = File.Create(cachedImagePath);
                await source.CopyToAsync(destination);
            }

            await Launcher.Default.OpenAsync(new OpenFileRequest(
                "Open habitat image",
                new ReadOnlyFile(cachedImagePath)));
        }
        catch (IOException exception)
        {
            await DisplayAlert(
                "Unable to open image",
                $"The habitat image could not be opened: {exception.Message}",
                "OK");
        }
        catch (FeatureNotSupportedException exception)
        {
            await DisplayAlert(
                "Unable to open image",
                $"The habitat image could not be opened: {exception.Message}",
                "OK");
        }
    }
}

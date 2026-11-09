using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens;

public partial class HabitatTypeSummaryScreen : ContentPage
{
    public HabitatTypeSummaryScreen()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshHabitatSummary();
    }

    private void RefreshHabitatSummary()
    {
        var seenSpecies = HabitatTypeService.SeenSpecies;
        var possibleTypes = HabitatTypeService.PossibleHabitatTypes;

        ObservedSpeciesLabel.Text = seenSpecies.Count > 0
            ? string.Join(", ", seenSpecies.OrderBy(species => species))
            : "No species recorded";

        CandidateTypesLabel.Text = possibleTypes.Count > 0
            ? string.Join(", ", possibleTypes.Select(type => type.Code))
            : "None";

        try
        {
            var habitatType = HabitatTypeService.GetCurrentHabitatType();
            HabitatTypeLabel.Text = habitatType.Code;
            IndicatorSpeciesLabel.Text =
                $"{habitatType.IndicatorCommon} ({habitatType.IndicatorLatin})";
        }
        catch (InvalidOperationException)
        {
            HabitatTypeLabel.Text = "No matching habitat type";
            IndicatorSpeciesLabel.Text = "Add a tree species from the selected habitat variant.";
        }
    }
}

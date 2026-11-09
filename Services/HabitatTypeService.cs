using MOBWEB_TEST.Models.Habitats;

namespace MOBWEB_TEST.Services;

public static class HabitatTypeService
{
    private static readonly HashSet<string> seenSpecies = new(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<HabitatType> possibleHabitatTypes = new();
    private static HabitatVariant habitatVariant = HabitatVariantRegistry.Get("IE");

    /// <summary>
    /// The tree species currently observed anywhere in the active stand.
    /// </summary>
    public static IReadOnlyCollection<string> SeenSpecies
    {
        get
        {
            Refresh();
            return seenSpecies;
        }
    }

    /// <summary>
    /// The habitat types supported by the observed overstory species.
    /// </summary>
    public static IReadOnlyCollection<HabitatType> PossibleHabitatTypes
    {
        get
        {
            Refresh();
            return possibleHabitatTypes;
        }
    }

    /// <summary>
    /// Selects the habitat definitions used for inference.
    /// </summary>
    public static void SetVariant(string variantCode)
    {
        habitatVariant = HabitatVariantRegistry.Get(variantCode);
        Refresh();
    }

    /// <summary>
    /// Rebuilds the tracked species and candidate habitat types from the active stand.
    /// </summary>
    public static void Refresh()
    {
        seenSpecies.Clear();
        possibleHabitatTypes.Clear();

        foreach (var plot in DataService.CurrentStand?.PlotList ?? [])
        {
            foreach (var tree in plot.TreeList ?? [])
            {
                if (!string.IsNullOrWhiteSpace(tree.Species))
                    seenSpecies.Add(tree.Species.Trim());
            }
        }

        var matchingSeries = GetHighestMoistureSeries();

        // Flatten the highest-moisture series into its candidate habitat types.
        foreach (var habitatType in matchingSeries.SelectMany(series => series.Types))
            possibleHabitatTypes.Add(habitatType);
    }

    /// <summary>
    /// Returns the most likely habitat type based on the observed tree species.
    /// </summary>
    public static HabitatType GetCurrentHabitatType()
    {
        Refresh();

        if (possibleHabitatTypes.Count == 0)
        {
            throw new InvalidOperationException(
                $"No habitat type matches the observed species in the {habitatVariant.VariantCode} variant.");
        }

        var matchingSeries = GetHighestMoistureSeries();

        return matchingSeries[0].Types[0];
    }

    private static List<HabitatSeries> GetHighestMoistureSeries()
    {
        // Find habitat series whose overstory species have been observed.
        var matchingSeries = habitatVariant.Series
            .Where(series => series.OverstorySpecies.Any(seenSpecies.Contains))
            .ToList();

        if (matchingSeries.Count == 0)
            return matchingSeries;

        // Identify the greatest moisture rank among the matching series.
        var highestMoistureRank = matchingSeries.Max(series => series.MoistureRank);
        // Exclude every matching series below the highest moisture rank.
        return matchingSeries
            .Where(series => series.MoistureRank == highestMoistureRank)
            .ToList();
    }
}

using MOBWEB_TEST.Models.Habitats.Fvs;

namespace MOBWEB_TEST.Services;

public static class HabitatTypeService
{
    private static readonly HashSet<string> seenSpecies = new(StringComparer.OrdinalIgnoreCase);
    private static readonly List<FvsHabitatType> possibleHabitatTypes = new();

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
    /// The habitat types of the highest-ranked series supported by the observed overstory species,
    /// ordered by FVS code.
    /// </summary>
    public static IReadOnlyCollection<FvsHabitatType> PossibleHabitatTypes
    {
        get
        {
            Refresh();
            return possibleHabitatTypes;
        }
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

        var series = GetHighestCodeSeries();

        if (series is not null)
            possibleHabitatTypes.AddRange(series.Types.OrderBy(type => type.FvsCode));
    }

    /// <summary>
    /// Returns the base habitat type of the highest FVS-code series supported by the observed tree species.
    /// </summary>
    public static FvsHabitatType GetCurrentHabitatType()
    {
        Refresh();

        var series = GetHighestCodeSeries()
            ?? throw new InvalidOperationException(
                $"No habitat type matches the observed species in the {FvsHabitatCatalog_IE.VariantCode} variant.");

        return series.BaseType;
    }

    private static FvsHabitatSeries? GetHighestCodeSeries()
    {
        // Among the series whose overstory species have been observed, the highest FVS code wins.
        return FvsHabitatCatalog_IE.Series
            .Where(series => series.OverstorySpecies.Any(seenSpecies.Contains))
            .MaxBy(series => series.Rank);
    }
}

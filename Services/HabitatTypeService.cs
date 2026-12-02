using FRASS.HabitatTyping.Catalog;

namespace MOBWEB_TEST.Services;

public static class HabitatTypeService
{
    /// <summary>
    /// Returns the habitat types of the highest FVS-code series supported by the given tree species,
    /// ordered by FVS code. Empty when no series matches.
    /// </summary>
    public static IReadOnlyList<FvsHabitatType> GetPossibleHabitatTypes(IEnumerable<string> species)
    {
        var speciesSet = new HashSet<string>(
            species.Where(code => !string.IsNullOrWhiteSpace(code)).Select(code => code.Trim()),
            StringComparer.OrdinalIgnoreCase);

        return GetHighestCodeSeries(speciesSet)?.Types.OrderBy(type => type.FvsCode).ToList()
            ?? [];
    }

    private static FvsHabitatSeries? GetHighestCodeSeries(IReadOnlySet<string> species)
    {
        // Among the series whose overstory species have been observed, the highest FVS code wins.
        return FvsHabitatCatalog_IE.Series
            .Where(series => series.OverstorySpecies.Any(species.Contains))
            .MaxBy(series => series.Rank);
    }
}

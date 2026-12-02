namespace FRASS.HabitatTyping.Catalog;

/// <summary>
/// A forest series and its FVS habitat types. Series are ranked by the FVS code of their
/// base type (ABGR 500 &gt; PSME 200 &gt; PIPO 100), which replaces the former moisture rank.
/// </summary>
/// <param name="Code">Series code (PIPO, PSME or ABGR).</param>
/// <param name="OverstorySpecies">Tree species that place a stand in this series: 2- and 4-letter codes plus the common name used by the tree entry species picker. Matched case-insensitively.</param>
/// <param name="Types">Habitat types in this series, ordered by FVS code.</param>
public sealed record FvsHabitatSeries(
    string Code,
    IReadOnlyList<string> OverstorySpecies,
    IReadOnlyList<FvsHabitatType> Types)
{
    /// <summary>The bare series type (for example, ABGR 500).</summary>
    public FvsHabitatType BaseType => Types.First(type => type.IsSeriesBase);

    /// <summary>Ordering rank for the series: the FVS code of its base type.</summary>
    public int Rank => BaseType.FvsCode;
}

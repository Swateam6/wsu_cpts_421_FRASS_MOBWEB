
namespace MOBWEB_TEST.Models.Habitats;

/// <summary>
/// Leaf-level habitat type entry that represents one specific habitat code and its indicator species.
/// </summary>
/// <param name="SeriesCode">Overstory series this habitat type belongs to (for example, PIPO or ABGR).</param>
/// <param name="Code">Canonical habitat type code used by field guides and inference rules.</param>
/// <param name="IndicatorCommon">Primary indicator plant common name.</param>
/// <param name="IndicatorLatin">Primary indicator plant scientific name.</param>
/// <param name="LookFor">Optional supporting species or cue collection.</param>
public sealed record HabitatType(
    string SeriesCode,
    string Code,
    string IndicatorCommon,
    string IndicatorLatin,
    IReadOnlyList<string>? LookFor = null);

/// <summary>
/// Mid-level grouping that defines a single overstory series and its candidate habitat types.
/// </summary>
/// <param name="Code">Series code representing the dominant overstory group.</param>
/// <param name="MoistureRank">Relative moisture level lower: drier, higher: more mesic.</param>
/// <param name="OverstorySpecies">Species codes that qualify a stand for this series.</param>
/// <param name="Types">Candidate habitat types nested under this series.</param>
public sealed record HabitatSeries(
    string Code,
    int MoistureRank,
    IReadOnlyList<string> OverstorySpecies,
    IReadOnlyList<HabitatType> Types);

/// <summary>
/// Top-level variant package containing all habitat series and optional cross-series indicators for one FVS variant.
/// </summary>
/// <param name="VariantCode">FVS variant identifier (IE, BM, EM...).</param>
/// <param name="Series">Full set of ordered habitat series definitions for the variant.</param>
/// <param name="AdditionalIndicatorSpecies">Optional contextual species.</param>
public sealed record HabitatVariant(
    string VariantCode,
    IReadOnlyList<HabitatSeries> Series,
    IReadOnlyList<string>? AdditionalIndicatorSpecies = null);
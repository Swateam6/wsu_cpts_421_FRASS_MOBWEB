namespace MOBWEB_TEST.Models.Habitats.Fvs;

/// <summary>
/// One Inland Empire FVS habitat type, identified by its numeric FVS code.
/// Simplified port of the FRASS IE three-series crosswalk; carries no diagnostic key logic.
/// </summary>
/// <param name="FvsCode">Numeric FVS habitat type code (for example, 520).</param>
/// <param name="SeriesCode">Forest series this type belongs to (PIPO, PSME or ABGR).</param>
/// <param name="Code">Association code (for example, ABGR/CLUN), or the bare series code for the series base type.</param>
/// <param name="IndicatorCommon">Indicator plant common name; the climax tree for a series base type.</param>
/// <param name="IndicatorLatin">Indicator plant scientific name; the climax tree for a series base type.</param>
public sealed record FvsHabitatType(
    int FvsCode,
    string SeriesCode,
    string Code,
    string IndicatorCommon,
    string IndicatorLatin)
{
    /// <summary>True when this entry is the bare series type (for example, ABGR 500).</summary>
    /// <summary>Picker-friendly label, for example "ABGR/CLUN (520)".</summary>
    public string DisplayName => $"{Code} ({FvsCode})";

    public bool IsSeriesBase => string.Equals(Code, SeriesCode, StringComparison.OrdinalIgnoreCase);

    /// <summary>Bundled habitat image file name, following the app's asset naming (for example, abgr_clun_520_habtyp.webp).</summary>
    public string HabitatImage => $"{ImageStem}_habtyp.webp";

    /// <summary>Bundled indicator plant image file name (for example, abgr_clun_520_plant.webp).</summary>
    public string PlantImage => $"{ImageStem}_plant.webp";

    private string ImageStem => $"{Code.Replace('/', '_').ToLowerInvariant()}_{FvsCode}";
}

namespace MOBWEB_TEST.Models.Habitats;

/// <summary>
/// Registry for accessing the habitat variants associated with a given FVS variant identifier (IE, BM, EM...).
/// </summary>
public static class HabitatVariantRegistry
{
    private static readonly IReadOnlyDictionary<string, HabitatVariant> _variants =
        new Dictionary<string, HabitatVariant>(StringComparer.OrdinalIgnoreCase)
        {
            ["IE"] = HabitatTypeData_IE.Data,
            ["BM"] = HabitatTypeData_BM.Data,
            ["EM"] = HabitatTypeData_EM.Data
        };

    public static HabitatVariant Get(string variantCode)
    {
        if (string.IsNullOrWhiteSpace(variantCode))
            throw new ArgumentException("Variant code is required.", nameof(variantCode));

        if (_variants.TryGetValue(variantCode, out var variant))
            return variant;

        throw new KeyNotFoundException($"Unknown habitat variant '{variantCode}'.");
    }

    public static bool TryGet(string variantCode, out HabitatVariant? variant) =>
        _variants.TryGetValue(variantCode, out variant);

    public static IReadOnlyCollection<string> SupportedCodes => _variants.Keys.ToList().AsReadOnly();
}
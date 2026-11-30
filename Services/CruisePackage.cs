using System.Text.Json;
using System.Text.Json.Serialization;

namespace MOBWEB_TEST.Services
{
    // expected input from web service, which is a JSON file with a list of stands and plots
    public class CruisePackage
    {
        [JsonPropertyName("schemaVersion")] public int SchemaVersion { get; set; }
        [JsonPropertyName("packageId")] public string PackageId { get; set; } = "";
        [JsonPropertyName("cruiseName")] public string CruiseName { get; set; } = "";
        [JsonPropertyName("createdUtc")] public DateTime? CreatedUtc { get; set; }
        [JsonPropertyName("notes")] public string? Notes { get; set; }
        [JsonPropertyName("design")] public PackageDesign? Design { get; set; }
        [JsonPropertyName("stands")] public List<PackageStand> Stands { get; set; } = new();
    }

    public class PackageDesign
    {
        [JsonPropertyName("isFixedPlot")] public bool IsFixedPlot { get; set; }
        // BAF for a prism cruise, radius in feet for fixed plots
        [JsonPropertyName("plotSize")] public double PlotSize { get; set; }
        [JsonPropertyName("minDbhIn")] public double? MinDbhIn { get; set; }
    }

    public class PackageParcel
    {
        [JsonPropertyName("table")] public string Table { get; set; } = "";
        [JsonPropertyName("objectId")] public string ObjectId { get; set; } = "";
        [JsonPropertyName("label")] public string? Label { get; set; }
    }

    public class PackageStand
    {
        [JsonPropertyName("sourceTable")] public string SourceTable { get; set; } = "";
        [JsonPropertyName("objectId")] public string ObjectId { get; set; } = "";
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("acres")] public double Acres { get; set; }
        [JsonPropertyName("parcel")] public PackageParcel? Parcel { get; set; }
        [JsonPropertyName("attributes")] public Dictionary<string, JsonElement>? Attributes { get; set; }
        [JsonPropertyName("plotsPerAcre")] public double PlotsPerAcre { get; set; }
        [JsonPropertyName("plots")] public List<PackagePlot> Plots { get; set; } = new();

        // A column from the stand layer's own attributes, matched case-insensitively
        public string? Attr(params string[] names)
        {
            if (Attributes == null) return null;
            foreach (var kv in Attributes)
                foreach (var n in names)
                    if (string.Equals(kv.Key, n, StringComparison.OrdinalIgnoreCase))
                        return kv.Value.ValueKind == JsonValueKind.String ? kv.Value.GetString() : kv.Value.ToString();
            return null;
        }
    }

    public class PackagePlot
    {
        [JsonPropertyName("plotNo")] public int PlotNo { get; set; }
        [JsonPropertyName("geom")] public PackageGeom? Geom { get; set; }
    }

    public class PackageGeom
    {
        // GeoJSON order: [longitude, latitude]
        [JsonPropertyName("coordinates")] public double[]? Coordinates { get; set; }
    }
}

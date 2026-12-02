// -----------------------------------------------------------------------------
// FvsHabitatCatalog_IE.cs
//
// Simplified port of the FRASS Inland Empire three-series crosswalk
// (FRASS_IE_ThreeSeries_FieldWorkflow, November 11, 2026): the 33 FVS habitat
// type codes for the PIPO, PSME and ABGR series.
//
// Only the catalog is ported. The USFS diagnostic keys, cruiser review
// workflow and stand-closeout workflow are intentionally not included.
//
// Scientific reference: Cooper, Neiman & Roberts (1991), USDA Forest Service
// GTR INT-236; FVS Inland Empire variant code catalog.
// -----------------------------------------------------------------------------

using System.Diagnostics.CodeAnalysis;

namespace FRASS.HabitatTyping.Catalog;

public static class FvsHabitatCatalog_IE
{
    public const string VariantCode = "IE";

    /// <summary>Series in ascending FVS code order.</summary>
    public static IReadOnlyList<FvsHabitatSeries> Series { get; } =
    [
        new FvsHabitatSeries(
            Code: "PIPO",
            OverstorySpecies: ["PP", "PIPO", "ponderosa pine"],
            Types:
            [
                new(100, "PIPO", "PIPO", "Ponderosa pine", "Pinus ponderosa"),
                new(110, "PIPO", "PIPO/AND", "Bluestem", "Andropogon spp."),
                new(130, "PIPO", "PIPO/AGSP", "Bluebunch wheatgrass", "Pseudoroegneria spicata"),
                new(140, "PIPO", "PIPO/FEID", "Idaho fescue", "Festuca idahoensis"),
                new(160, "PIPO", "PIPO/PUTR", "Antelope bitterbrush", "Purshia tridentata"),
                new(170, "PIPO", "PIPO/SYAL", "Common snowberry", "Symphoricarpos albus"),
                new(180, "PIPO", "PIPO/PRVI", "Chokecherry", "Prunus virginiana"),
                new(190, "PIPO", "PIPO/PHMA", "Ninebark", "Physocarpus malvaceus")
            ]),
        new FvsHabitatSeries(
            Code: "PSME",
            OverstorySpecies: ["DF", "PSME", "Douglas-fir"],
            Types:
            [
                new(200, "PSME", "PSME", "Douglas-fir", "Pseudotsuga menziesii"),
                new(210, "PSME", "PSME/AGSP", "Bluebunch wheatgrass", "Pseudoroegneria spicata"),
                new(220, "PSME", "PSME/FEID", "Idaho fescue", "Festuca idahoensis"),
                new(230, "PSME", "PSME/FESC", "Rough fescue", "Festuca scabrella"),
                new(250, "PSME", "PSME/VACA", "Dwarf huckleberry", "Vaccinium caespitosum"),
                new(260, "PSME", "PSME/PHMA", "Ninebark", "Physocarpus malvaceus"),
                new(280, "PSME", "PSME/VAGL", "Blue huckleberry", "Vaccinium globulare"),
                new(290, "PSME", "PSME/LIBO", "Twinflower", "Linnaea borealis"),
                new(310, "PSME", "PSME/SYAL", "Common snowberry", "Symphoricarpos albus"),
                new(320, "PSME", "PSME/CARU", "Pinegrass", "Calamagrostis rubescens"),
                new(330, "PSME", "PSME/CAGE", "Elk sedge", "Carex geyeri"),
                new(340, "PSME", "PSME/SPBE", "White spiraea", "Spiraea betulifolia"),
                new(350, "PSME", "PSME/ARUV", "Kinnikinnick", "Arctostaphylos uva-ursi"),
                new(360, "PSME", "PSME/JUCO", "Common juniper", "Juniperus communis"),
                new(370, "PSME", "PSME/ARCO", "Heartleaf arnica", "Arnica cordifolia"),
                new(380, "PSME", "PSME/SYOR", "Mountain snowberry", "Symphoricarpos oreophilus")
            ]),
        new FvsHabitatSeries(
            Code: "ABGR",
            OverstorySpecies: ["GF", "ABGR", "grand fir"],
            Types:
            [
                new(500, "ABGR", "ABGR", "Grand fir", "Abies grandis"),
                new(505, "ABGR", "ABGR/SPBE", "White spiraea", "Spiraea betulifolia"),
                new(506, "ABGR", "ABGR/PHMA", "Ninebark", "Physocarpus malvaceus"),
                new(510, "ABGR", "ABGR/XETE", "Beargrass", "Xerophyllum tenax"),
                new(515, "ABGR", "ABGR/VAGL", "Blue huckleberry", "Vaccinium globulare"),
                new(516, "ABGR", "ABGR/ASCA", "Wild ginger", "Asarum caudatum"),
                new(520, "ABGR", "ABGR/CLUN", "Queencup beadlily", "Clintonia uniflora"),
                new(529, "ABGR", "ABGR/SETR", "Arrowleaf groundsel", "Senecio triangularis"),
                new(590, "ABGR", "ABGR/LIBO", "Twinflower", "Linnaea borealis")
            ])
    ];

    private static readonly IReadOnlyDictionary<int, FvsHabitatType> byCode =
        Series.SelectMany(series => series.Types).ToDictionary(type => type.FvsCode);

    /// <summary>Every habitat type in the catalog, ordered by FVS code.</summary>
    public static IReadOnlyList<FvsHabitatType> All { get; } =
        byCode.Values.OrderBy(type => type.FvsCode).ToList();

    public static bool TryGet(int fvsCode, [NotNullWhen(true)] out FvsHabitatType? habitatType) =>
        byCode.TryGetValue(fvsCode, out habitatType);
}

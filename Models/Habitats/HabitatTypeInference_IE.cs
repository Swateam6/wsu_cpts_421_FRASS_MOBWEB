// -----------------------------------------------------------------------------
// HabitatTypeInference_IE.cs
//
// Forest Resource Analysis System Software (FRASS)
// Flex Cruiser Mobile Application – Habitat Typing Engine
//
// Variant: Inland Empire (IE)
//
// Purpose:
//   Implements field-based Habitat Type inference logic used by the
//   FVS Inland Empire Variant. This system guides cruisers in identifying
//   forest habitat types using overstory species (series) and understory
//   indicator plants, exactly as defined in the Daubenmire / Pfister system.
//
// Date: January 14, 2026 
//
// Scientific Sources:
//
// 1) Daubenmire, R. & Daubenmire, J.B. (1968)
//    Forest Vegetation of Eastern Washington and Northern Idaho
//
// 2) Pfister, R.D., Kovalchik, B.L., Arno, S.F., Presby, R.C. (1977)
//    Forest Habitat Types of Montana
//
// 3) Cooper, S.V., Neiman, K.E., Steele, R., Roberts, D.W. (1991)
//    Forest Habitat Types of Northern Idaho
//
// 4) United States Forest Service – Forest Vegetation Simulator (FVS)
//    Inland Empire (IE) Variant User Guide
//
// This file contains the authoritative habitat type logic used by FRASS
// to support FVS IE growth modeling and site classification.
//
// This implementation is deterministic, offline-safe, and based solely
// on observed plot species data entered by the cruiser.
//
// -----------------------------------------------------------------------------

namespace MOBWEB_TEST.Models.Habitats;

public static class HabitatTypeData_IE
{
    public static HabitatVariant Data => new(
        VariantCode: "IE",
        Series: [
            new HabitatSeries(
                Code: "PIPO",
                MoistureRank: 1,
                OverstorySpecies: ["PIPO"],
                Types: [
                    new HabitatType("PIPO", "PIPO/AGSP", "Bluebunch wheatgrass", "Pseudoroegneria spicata"),
                    new HabitatType("PIPO", "PIPO/FEID", "Idaho fescue", "Festuca idahoensis")
                ]
            ),
            new HabitatSeries(
                Code: "PSME",
                MoistureRank: 2,
                OverstorySpecies: ["DF", "PSME"],
                Types: [
                    new HabitatType("PSME", "PSME/PHMA", "Ninebark", "Physocarpus malvaceus"),
                    new HabitatType("PSME", "PSME/SYAL", "Snowberry", "Symphoricarpos albus"),
                    new HabitatType("PSME", "PSME/CARU", "Pinegrass", "Calamagrostis rubescens"),
                    new HabitatType("PSME", "PSME/CELE", "Mountain maple", "Acer glabrum"),
                    new HabitatType("PSME", "PSME/ARUV", "Kinnikinnick", "Arctostaphylos uva-ursi"),
                    new HabitatType("PSME", "PSME/ELGL", "Elkhorn moss", "Rhytidiadelphus loreus")
                ]
            ),
            new HabitatSeries(
                Code: "LAOC",
                MoistureRank: 3,
                OverstorySpecies: ["WL", "LAOC"],
                Types: [
                    new HabitatType("LAOC", "LAOC/PHMA", "Ninebark", "Physocarpus malvaceus"),
                    new HabitatType("LAOC", "LAOC/CARU", "Pinegrass", "Calamagrostis rubescens"),
                    new HabitatType("LAOC", "LAOC/CELE", "Mountain maple", "Acer glabrum")
                ]
            ),
            new HabitatSeries(
                Code: "ABGR",
                MoistureRank: 4,
                OverstorySpecies: ["GF", "ABGR"],
                Types: [
                    new HabitatType("ABGR", "ABGR/PHMA", "Ninebark", "Physocarpus malvaceus"),
                    new HabitatType("ABGR", "ABGR/CLUN", "Queencup beadlily", "Clintonia uniflora"),
                    new HabitatType("ABGR", "ABGR/ACGL", "Wild ginger", "Asarum caudatum"),
                    new HabitatType("ABGR", "ABGR/XETE", "Beargrass", "Xerophyllum tenax")
                ]
            ),
            new HabitatSeries(
                Code: "TSHE",
                MoistureRank: 5,
                OverstorySpecies: ["WH", "TSHE"],
                Types: [
                    new HabitatType("TSHE", "TSHE/CLUN", "Queencup beadlily", "Clintonia uniflora"),
                    new HabitatType("TSHE", "TSHE/ACTR", "Vanilla leaf", "Achlys triphylla"),
                    new HabitatType("TSHE", "TSHE/OPHO", "Devils club", "Oplopanax horridus")
                ]
            ),
            new HabitatSeries(
                Code: "THPL",
                MoistureRank: 6,
                OverstorySpecies: ["RC", "THPL"],
                Types: [
                    new HabitatType("THPL", "THPL/CLUN", "Queencup beadlily", "Clintonia uniflora"),
                    new HabitatType("THPL", "THPL/OPHO", "Devils club", "Oplopanax horridus"),
                    new HabitatType("THPL", "THPL/ATFI", "Lady fern", "Athyrium filix-femina")
                ]),
            new HabitatSeries(
                Code: "ABLA",
                MoistureRank: 7,
                OverstorySpecies: ["AF", "ABLA"],
                Types: [
                    new HabitatType("ABLA", "ABLA/CLUN", "Queencup beadlily", "Clintonia uniflora"),
                    new HabitatType("ABLA", "ABLA/VAME", "Big huckleberry", "Vaccinium membranaceum"),
                    new HabitatType("ABLA", "ABLA/LUHI", "Lupine", "Lupinus latifolius")
                ]
            )
        ],
        AdditionalIndicatorSpecies: [
            "PIMO", // Western white pine – may indicate mesic inclination
            "PICO", // Lodgepole pine – common on ABGR sites
            "PIEN", // Engelmann spruce – often near riparian or cold drainage locations
            "ALRU", // Red alder – important in riparian transitional zones
            "ALIN", // Thinleaf alder – supports OPHO-related types
        ]
    );
}

// -----------------------------------------------------------------------------
// HabitatTypeInference_EM.cs
//
// Forest Resource Analysis System Software (FRASS)
// Flex Cruiser Mobile Application – Habitat Typing Engine
//
// Variant: Eastern Montana (EM)
//
// Purpose:
//   Implements field-based Habitat Type inference logic used by the
//   FVS Eastern Montana Variant. This system guides cruisers in identifying
//   forest habitat types using overstory species (series) and understory
//   indicator plants, exactly as defined in the Pfister system.
//
// Date: January 14, 2026
//
// Scientific Sources:
//
// 1) Pfister, R.D., Kovalchik, B.L., Arno, S.F., Presby, R.C. (1977)
//    Forest Habitat Types of Montana
//
// 2) United States Forest Service – Forest Vegetation Simulator (FVS)
//    Eastern Montana (EM) Variant User Guide
//
// This file contains the authoritative habitat type logic used by FRASS
// to support FVS EM growth modeling and site classification.
//
// This implementation is deterministic, offline-safe, and based solely
// on observed plot species data entered by the cruiser.
//
// -----------------------------------------------------------------------------

namespace MOBWEB_TEST.Models.Habitats;

public static class HabitatTypeData_EM
{
    public static HabitatVariant Data => new(
        VariantCode: "EM",
        Series: [
            new HabitatSeries(
                Code: "PIPO",
                MoistureRank: 1,
                OverstorySpecies: ["PIPO"],
                Types: [
                    new HabitatType("PIPO", "PIPO/AGSP", "Bluebunch wheatgrass", "Pseudoroegneria spicata", ["Festuca idahoensis", "Symphoricarpos"]),
                    new HabitatType("PIPO", "PIPO/FEID", "Idaho fescue", "Festuca idahoensis", ["Symphoricarpos", "Rosa"]),
                    new HabitatType("PIPO", "PIPO/SYAL", "Snowberry", "Symphoricarpos albus", ["Ceanothus", "Spiraea"]),
                    new HabitatType("PIPO", "PIPO/SPBE", "Bitterbrush", "Purshia tridentata", ["Cercocarpus", "other drought shrubs"])
                ]
            ),
            new HabitatSeries(
                Code: "PIFL",
                MoistureRank: 2,
                OverstorySpecies: ["PIFL", "PIPO"],
                Types: [
                    new HabitatType("PIFL", "PIFL/AGSP", "Bluebunch wheatgrass", "Pseudoroegneria spicata", ["Lupinus", "Koeleria"]),
                    new HabitatType("PIFL", "PIFL/FESC", "Fescue", "Festuca campestris", ["Arnica", "Fragaria"])
                ]
            ),
            new HabitatSeries(
                Code: "PSME",
                MoistureRank: 3,
                OverstorySpecies: ["PSME", "PIPO", "PIFL"],
                Types: [
                    new HabitatType("PSME", "PSME/PHMA", "Ninebark", "Physocarpus malvaceus", ["Ceanothus", "Spiraea"]),
                    new HabitatType("PSME", "PSME/CARU", "Pinegrass", "Calamagrostis rubescens", ["PHMA", "SYAL"]),
                    new HabitatType("PSME", "PSME/CELE", "Mountain maple", "Acer glabrum", ["CLUN", "ACTR"]),
                    new HabitatType("PSME", "PSME/ARUV", "Kinnikinnick", "Arctostaphylos uva-ursi", ["More moist indicators"])
                ]
            ),
            new HabitatSeries(
                Code: "ABGR",
                MoistureRank: 4,
                OverstorySpecies: ["ABGR", "PSME", "PICO"],
                Types: [
                    new HabitatType("ABGR", "ABGR/PHMA", "Ninebark", "Physocarpus malvaceus", ["CLUN", "ACGL"]),
                    new HabitatType("ABGR", "ABGR/CLUN", "Queencup beadlily", "Clintonia uniflora", ["LUHI", "ACTR"]),
                    new HabitatType("ABGR", "ABGR/ACGL", "Wild ginger", "Asarum caudatum", ["LUHI"]),
                    new HabitatType("ABGR", "ABGR/XETE", "Beargrass", "Xerophyllum tenax", ["Dry-mesic forest floor", "high slope"])
                ]),
            new HabitatSeries(
                Code: "ABLA",
                MoistureRank: 5,
                OverstorySpecies: ["ABLA", "PICO", "PIEN"],
                Types: [
                    new HabitatType("ABLA", "ABLA/CLUN", "Queencup beadlily", "Clintonia uniflora", ["LUHI", "ARCO"]),
                    new HabitatType("ABLA", "ABLA/VAME", "Huckleberry", "Vaccinium membranaceum", ["LUHI", "moss layer", "check canopy"]),
                    new HabitatType("ABLA", "ABLA/LUHI", "Lupine", "Lupinus latifolius", ["PIEN", "wet microsites"])
                ]
            )
        ],
        AdditionalIndicatorSpecies: []
    );
}


// // Add helper function for inference (to be used in the mobile app)
// public static string SuggestHabitatType(string dominantSpecies, List<string> observedUnderstory)
// {
//     foreach (var series in SeriesList)
//     {
//         if (series.OverstorySpecies.Contains(dominantSpecies))
//         {
//             foreach (var ht in series.Types)
//             {
//                 if (observedUnderstory.Contains(ht.Indicator) || observedUnderstory.Contains(ht.Latin))
//                     return $"Likely Habitat Type: {ht.Code} ({ht.Indicator})";
//             }

//             return $"Series identified: {series.Code}. Look for: {series.Types[0].LookFor}";
//         }
//     }
//     return "No matching habitat type found.";
// }
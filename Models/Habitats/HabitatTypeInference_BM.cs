// -----------------------------------------------------------------------------
// HabitatTypeInference_BM.cs
//
// Forest Resource Analysis System Software (FRASS)
// Flex Cruiser Mobile Application – Habitat Typing Engine
//
// Variant: Blue Mountains (BM)
//
// Purpose:
//   Implements field-based Habitat Type inference logic used by the
//   FVS Blue Mountains Variant. This system guides cruisers in identifying
//   forest habitat types using overstory species (series) and understory
//   indicator plants, exactly as defined in the Blue Mountains plant
//   association system derived from Pfister and local USFS classification.
//
// Date: January 15, 2026 
//
// Scientific Sources:
//
// 1) Pfister, R.D., Kovalchik, B.L., Arno, S.F., Presby, R.C. (1977)
//    Forest Habitat Types of Montana
//
// 2) Johnson, C.G., Simon, S.A., et al. (1994–2003)
//    Plant Associations of the Blue and Ochoco Mountains
//
// 3) United States Forest Service – Forest Vegetation Simulator (FVS)
//    Blue Mountains (BM) Variant User Guide
//
// This file contains the authoritative habitat type logic used by FRASS
// to support FVS BM growth modeling and site classification.
//
// This implementation is deterministic, offline-safe, and based solely
// on observed plot species data entered by the cruiser.
//
// -----------------------------------------------------------------------------

namespace MOBWEB_TEST.Models.Habitats;

public static class HabitatTypeData_BM
{
    public static HabitatVariant Data => new(
        VariantCode: "BM",
        Series: [
            new HabitatSeries(
                Code: "PIPO",
                MoistureRank: 1,
                OverstorySpecies: ["PIPO"],
                Types: [
                    new HabitatType("PIPO", "PIPO/AGSP", "Bluebunch wheatgrass", "Pseudoroegneria spicata", ["FEID", "SPBE"]),
                    new HabitatType("PIPO", "PIPO/FEID", "Idaho fescue", "Festuca idahoensis", ["SYAL", "CELE"]),
                    new HabitatType("PIPO", "PIPO/SYAL", "Common snowberry", "Symphoricarpos albus", ["PHMA", "ARUV"]),
                    new HabitatType("PIPO", "PIPO/ARTR", "Mountain big sagebrush", "Artemisia tridentata ssp. vaseyana", ["SYAL", "AGSP"])
                ]
            ),
            new HabitatSeries(
                Code: "PSME",
                MoistureRank: 2,
                OverstorySpecies: ["PSME"],
                Types: [
                    new HabitatType("PSME", "PSME/PHMA", "Ninebark", "Physocarpus malvaceus", ["SYAL", "CELE"]),
                    new HabitatType("PSME", "PSME/CELE", "Mountain maple", "Acer glabrum", ["ACGL", "CLUN"]),
                    new HabitatType("PSME", "PSME/CARU", "Pinegrass", "Calamagrostis rubescens", ["CLUN", "LUHI"])
                ]
            ),
            new HabitatSeries(
                Code: "ABGR",
                MoistureRank: 3,
                OverstorySpecies: ["ABGR"],
                Types: [
                    new HabitatType("ABGR", "ABGR/PHMA", "Ninebark", "Physocarpus malvaceus", ["CLUN", "XETE"]),
                    new HabitatType("ABGR", "ABGR/ACGL", "Wild ginger", "Asarum caudatum", ["LUHI", "ACTR"]),
                    new HabitatType("ABGR", "ABGR/CLUN", "Queencup beadlily", "Clintonia uniflora", ["LUHI"]),
                    new HabitatType("ABGR", "ABGR/XETE", "Beargrass", "Xerophyllum tenax", ["ACTR"])
                ]
            ),
            new HabitatSeries(
                Code: "ABLA2",
                MoistureRank: 4,
                OverstorySpecies: ["ABLA2"],
                Types: [
                    new HabitatType("ABLA2", "ABLA2/CLUN", "Queencup beadlily", "Clintonia uniflora", ["VAME", "LUHI"]),
                    new HabitatType("ABLA2", "ABLA2/VAME", "Huckleberry", "Vaccinium membranaceum", ["LUHI"]),
                    new HabitatType("ABLA2", "ABLA2/LUHI", "Lupine", "Lupinus latifolius", null)
                ]
            ),
            new HabitatSeries(
                Code: "TSHE",
                MoistureRank: 5,
                OverstorySpecies: ["TSHE"],
                Types: [
                    new HabitatType("TSHE", "TSHE/ACTR", "Vanilla leaf", "Achlys triphylla", ["OPHO"]),
                    new HabitatType("TSHE", "TSHE/OPHO", "Devil's club", "Oplopanax horridus", ["ATFI"])
                ]
            ),
            new HabitatSeries(
                Code: "THPL",
                MoistureRank: 6,
                OverstorySpecies: ["THPL"],
                Types: [
                    new HabitatType("THPL", "THPL/CLUN", "Queencup beadlily", "Clintonia uniflora", ["OPHO"]),
                    new HabitatType("THPL", "THPL/OPHO", "Devil's club", "Oplopanax horridus", ["ATFI"]),
                    new HabitatType("THPL", "THPL/ATFI", "Lady fern", "Athyrium filix-femina", null)
                ]
            )
        ]
    );
}

# Habitat Type Inference Engine – Blue Mountains (BM) Variant

**Part of the FRASS Flex Cruiser Mobile Application**

## Overview

This logic module enables *offline, deterministic inference* of forest **Habitat Types** for field cruisers working within the **Blue Mountains (BM)** variant region of the Forest Vegetation Simulator (FVS).

It analyzes observed **overstory trees** and **understory indicator species** to assign the most likely **Habitat Type** based on ecological series and mesic succession logic.

---

## Objectives

- **Support in-field identification** of forest habitat types without internet access
- Promote **accurate FVS variant selection** and site matching
- Assist cruisers in identifying **indicator species** and suggest what species to “Look For” if climax conditions are not yet observed
- Build intuitive **feedback prompts** based on mesic gradient logic and vegetation layers

---

## Data Source Integration

- **Overstory species** initiate the habitat series (e.g., PIPO, ABGR, TSHE)
- **Understory indicator species** determine the precise habitat type
- Internal logic maintains a **mesic-seeking hierarchy**, allowing the app to suggest progressively more moisture-tolerant indicator species if climax understory plants are not yet visible

---

## Key Features

| Feature | Description |
|--------|-------------|
| **Series-Level Analysis** | Based on dominant overstory species present in cruise plot |
| **Understory Classification** | Matches field-identified species with known indicator plants |
| **Mesic Gradient Guidance** | Prompts user to "Look For" more mesic understory species |
| **Offline Safe** | Fully functional without internet or server access |
| **Expandable** | Can be extended to other FVS variants using the same architecture |

---

## Scientific Basis

- Based on classification frameworks from:
  - *Pfister et al. (1977)* – Forest Habitat Types of Montana
  - *USFS Plant Association Guides – Blue and Ochoco Mountains*
  - *FVS BM Variant Overview*

---

## Usage in App

- The file `HabitatTypeInference_BM.cs` is included in the **Flex Cruiser App** build.
- During field data entry, when a cruiser enters both tree and shrub data, this module:
  - Determines current habitat type (if matched)
  - Offers **mesic-seeking prompts** if not yet matched
  - Supports logging of final Habitat Type at plot completion

---

## Example

**Input:**
- Overstory: PSME
- Understory: PHMA

**Inferred Type:**
- `PSME/PHMA` (Ninebark series)

**Prompted LookFor:**
- CELE (Mountain Maple), CLUN (Beadlily)

---

## File Summary

- `HabitatTypeInference_BM.cs`: Main logic engine
- Supports full suite of Blue Mountains forest types including:
  - PIPO/AGSP
  - PIPO/SYAL
  - PSME/PHMA
  - ABGR/XETE
  - ABLA2/LUHI
  - TSHE/OPHO
  - THPL/ATFI
  - *(and others)*

---

## Maintenance

- This module will evolve as new variants or associations are added.
- See `MesicGradientUtility.cs` for shared moisture logic.
- Next expansion: **Teton Variant** and **Central Idaho Variant**.

---

**FRASS | D&D Larix, LLC**  
*Last updated: January 15, 2026*
using FRASS.HabitatTyping.Catalog;

namespace FRASS.HabitatTyping.FieldWorkflow;

/// <summary>
/// The stand habitat type a cruiser confirmed at closeout; the one retained for FRASS and exported to FVS.
/// Create through <see cref="HabitatTypeFieldWorkflow.ConfirmStand"/>, which validates it.
/// </summary>
public sealed record StandHabitatSelection(FvsHabitatType HabitatType, string FieldNotes);

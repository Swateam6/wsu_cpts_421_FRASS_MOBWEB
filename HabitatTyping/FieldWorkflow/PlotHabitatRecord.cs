using FRASS.HabitatTyping.Catalog;

namespace FRASS.HabitatTyping.FieldWorkflow;

/// <summary>
/// The habitat type a cruiser confirmed for one plot.
/// Create through <see cref="HabitatTypeFieldWorkflow.ConfirmPlot"/>, which validates it.
/// </summary>
public sealed record PlotHabitatRecord(int PlotNumber, FvsHabitatType HabitatType, string FieldNotes);

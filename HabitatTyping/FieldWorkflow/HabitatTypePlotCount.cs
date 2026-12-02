using FRASS.HabitatTyping.Catalog;

namespace FRASS.HabitatTyping.FieldWorkflow;

/// <summary>How many plots in a stand were confirmed as one habitat type.</summary>
public sealed record HabitatTypePlotCount(FvsHabitatType HabitatType, int PlotCount);

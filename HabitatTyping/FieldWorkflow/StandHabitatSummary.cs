namespace FRASS.HabitatTyping.FieldWorkflow;

/// <summary>
/// Plot habitat types across a stand, shown to the cruiser at closeout.
/// This is information only: the stand type still needs a separate cruiser confirmation
/// (<see cref="HabitatTypeFieldWorkflow.ConfirmStand"/>).
/// </summary>
/// <param name="Distribution">Every confirmed type, most plots first; ties are ordered by higher FVS code.</param>
/// <param name="MostPrevalent">The type(s) with the most plots. Ties are all included; empty when no plot is classified.</param>
/// <param name="HighestFvsCode">The confirmed type with the highest numeric FVS code; null when no plot is classified.
/// Numeric order is not ecological or USFS key rank.</param>
/// <param name="ClassifiedPlots">Plots with a confirmed habitat type.</param>
/// <param name="UnclassifiedPlots">Plots in the stand without one.</param>
public sealed record StandHabitatSummary(
    IReadOnlyList<HabitatTypePlotCount> Distribution,
    IReadOnlyList<HabitatTypePlotCount> MostPrevalent,
    HabitatTypePlotCount? HighestFvsCode,
    int ClassifiedPlots,
    int UnclassifiedPlots);

namespace FRASS.HabitatTyping.FieldWorkflow;

/// <summary>
/// Help prompts the UI must display at plot habitat selection and at stand closeout.
/// Text is verbatim from the FRASS IE three-series field workflow (November 11, 2026).
/// </summary>
public static class HabitatTypeHelpText
{
    public const string PlotSelection =
        "At this plot, examine the habitat-type associations for the suggested " +
        "climax forest series. Use the HabTyp forest images and PLANT indicator " +
        "species images to recognize vegetation present on the site. Do not " +
        "select an association simply because its indicator is most abundant. " +
        "Follow the applicable identification-key sequence and consider the " +
        "highest-ranked habitat type supported by the field evidence. A higher " +
        "FVS code alone does not establish the correct habitat type. Record " +
        "the plot habitat type that you determine best represents the site.";

    public const string StandCloseout =
        "Review the habitat types recorded across the timber stand. The most " +
        "prevalent plot habitat type is presented first, followed by the " +
        "highest numerical FVS habitat-type code observed. These may differ. " +
        "Compare the plot distribution and site evidence, then confirm either " +
        "choice or select another valid Inland Empire habitat type based on " +
        "your professional field judgment. The cruiser-confirmed stand habitat " +
        "type is the one retained for FRASS and exported to FVS.";
}

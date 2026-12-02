using FRASS.HabitatTyping.Catalog;

namespace FRASS.HabitatTyping.FieldWorkflow;

/// <summary>
/// Plot and stand habitat type confirmation. Ported from <c>HabitatTypeFieldWorkflow</c> in
/// HabitatTypeInference_IE_ThreeSeries.cs (FRASS IE three-series field workflow, November 11, 2026).
/// <para>
/// None of these methods infer a habitat type. The cruiser makes every choice; these methods
/// only validate it and summarize it.
/// </para>
/// </summary>
public static class HabitatTypeFieldWorkflow
{
    /// <summary>Records the habitat type the cruiser selected for a plot.</summary>
    public static PlotHabitatRecord ConfirmPlot(int plotNumber, FvsHabitatType habitatType, string? fieldNotes)
    {
        RequireCatalogType(habitatType, nameof(habitatType));
        return new PlotHabitatRecord(plotNumber, habitatType, fieldNotes ?? "");
    }

    /// <summary>Summarizes the confirmed plot habitat types for stand closeout.</summary>
    /// <param name="confirmedPlots">One record per classified plot.</param>
    /// <param name="totalPlotCount">All plots in the stand, including those without a habitat type.</param>
    public static StandHabitatSummary SummarizeStand(IEnumerable<PlotHabitatRecord> confirmedPlots, int totalPlotCount)
    {
        ArgumentNullException.ThrowIfNull(confirmedPlots);
        var plots = confirmedPlots.ToList();

        if (plots.Any(plot => plot is null))
            throw new ArgumentException("Plot records cannot be null.", nameof(confirmedPlots));
        if (totalPlotCount < plots.Count)
            throw new ArgumentOutOfRangeException(nameof(totalPlotCount), "Total plot count is less than the number of classified plots.");
        if (plots.DistinctBy(plot => plot.PlotNumber).Count() != plots.Count)
            throw new ArgumentException("Each plot can have only one habitat record.", nameof(confirmedPlots));
        foreach (var plot in plots)
            RequireCatalogType(plot.HabitatType, nameof(confirmedPlots));

        var distribution = plots
            .GroupBy(plot => plot.HabitatType)
            .Select(group => new HabitatTypePlotCount(group.Key, group.Count()))
            .OrderByDescending(count => count.PlotCount)
            .ThenByDescending(count => count.HabitatType.FvsCode)
            .ToList();

        var topPlotCount = distribution.FirstOrDefault()?.PlotCount ?? 0;

        return new StandHabitatSummary(
            Distribution: distribution,
            MostPrevalent: distribution.Where(count => count.PlotCount == topPlotCount).ToList(),
            HighestFvsCode: distribution.MaxBy(count => count.HabitatType.FvsCode),
            ClassifiedPlots: plots.Count,
            UnclassifiedPlots: totalPlotCount - plots.Count);
    }

    /// <summary>
    /// Records the stand habitat type the cruiser confirmed. It may differ from both the most
    /// prevalent and the highest-code plot types. Field notes are required.
    /// </summary>
    public static StandHabitatSelection ConfirmStand(FvsHabitatType habitatType, string fieldNotes)
    {
        RequireCatalogType(habitatType, nameof(habitatType));
        if (string.IsNullOrWhiteSpace(fieldNotes))
            throw new ArgumentException("Cruiser confirmation and supporting field notes required.", nameof(fieldNotes));

        return new StandHabitatSelection(habitatType, fieldNotes);
    }

    private static void RequireCatalogType(FvsHabitatType habitatType, string paramName)
    {
        ArgumentNullException.ThrowIfNull(habitatType, paramName);
        if (!FvsHabitatCatalog_IE.TryGet(habitatType.FvsCode, out var catalogType) || catalogType != habitatType)
            throw new ArgumentOutOfRangeException(paramName, $"{habitatType.DisplayName} is not in the {FvsHabitatCatalog_IE.VariantCode} catalog.");
    }
}

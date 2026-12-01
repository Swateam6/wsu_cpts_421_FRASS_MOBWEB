using System.Text;

namespace MOBWEB_TEST.Services
{
    // cruise receipt formatter for display in the app and for printing
    public static class CruisePackageFormatter
    {
        private const int MaxPlotsShownPerStand = 10;   // keeps the label small for big cruises

        public static string Format(CruisePackage pkg)
        {
            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════");
            sb.AppendLine($"CRUISE: {pkg.CruiseName}");
            sb.AppendLine("═══════════════════════════════════════════");
            if (pkg.CreatedUtc.HasValue)
                sb.AppendLine($"Sent: {pkg.CreatedUtc.Value.ToLocalTime():g}");
            if (!string.IsNullOrWhiteSpace(pkg.Notes))
                sb.AppendLine($"Notes: {pkg.Notes}");

            var d = pkg.Design;
            if (d != null)
            {
                string design = d.IsFixedPlot
                    ? $"Fixed radius, {d.PlotSize:0.##} ft"
                    : $"BAF {d.PlotSize:0.##} (prism)";
                string minDbh = d.MinDbhIn.HasValue ? d.MinDbhIn.Value.ToString("0.#") + "\"" : "none";
                sb.AppendLine($"Plot type: {design}");
                sb.AppendLine($"Min DBH: {minDbh}");
            }
            sb.AppendLine($"Totals: {pkg.Stands.Count} stands, {pkg.Stands.Sum(s => s.Plots.Count)} plots");

            foreach (var s in pkg.Stands)
            {
                sb.AppendLine();
                sb.AppendLine($"── {s.Name} ({s.Plots.Count} plots) ──");
                sb.AppendLine($"  Source: {s.SourceTable} #{s.ObjectId}");
                if (s.Parcel != null) sb.AppendLine($"  Parcel: {s.Parcel.Label}");
                sb.AppendLine($"  Acres: {s.Acres:F2} | Plots/ac: {s.PlotsPerAcre:0.00}");

                foreach (var p in s.Plots.OrderBy(p => p.PlotNo).Take(MaxPlotsShownPerStand))
                {
                    var c = p.Geom?.Coordinates;     // GeoJSON order: [longitude, latitude]
                    sb.AppendLine(c != null && c.Length >= 2
                        ? $"  Plot {p.PlotNo}: ({c[1]:F5}, {c[0]:F5})"
                        : $"  Plot {p.PlotNo}: no location");
                }
                if (s.Plots.Count > MaxPlotsShownPerStand)
                    sb.AppendLine($"  ... and {s.Plots.Count - MaxPlotsShownPerStand} more");
            }
            return sb.ToString();
        }
    }
}
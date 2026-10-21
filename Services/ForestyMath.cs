using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOBWEB_TEST.Services
{
    public static class ForestyMath
    {

        public static double IsTreeIn(double dbh, double plotParameter, bool isFixedRadius,double slope)
        {

            // plotParameter = The constant radius (e.g., 37.2), BAF
            double radians = slope * (Math.PI / 180.0);
            double scf = 1.0 / Math.Cos(radians);

            double horizontalLimitingDistance;

            if (isFixedRadius)
            {
                // For fixed-radius plots, plotParameter is the fixed radius in feet (e.g., 37.24 ft for 1/10 acre)
                horizontalLimitingDistance = plotParameter;
            }
            else
            {
                // Variable-radius (BAF point sampling):
                // PRF = 8.708 / sqrt(BAF) (or 8.696 depending on your agency standard)
                double prf = 8.708 / Math.Sqrt(plotParameter);
                horizontalLimitingDistance = dbh * prf;
            }

            // 2. The maximum allowable ground/slope distance (hypotenuse)
            double maxSlopeDistance = horizontalLimitingDistance * scf;

            return maxSlopeDistance;
        }

        public static double GetMaxObservedPlotDistance(
        Models.Plot plot,
         double plotParameter,
          bool isFixedRadius,
         double slope)
        {
            if (plot == null) return 0.0;

            // 1. Fixed plot: DBH doesn't matter, return fixed cutoff directly
            if (isFixedRadius)
            {
                return IsTreeIn(dbh: 0, plotParameter, isFixedRadius: true, slope);
            }

            // 2. Variable plot: find the largest DBH on this plot across IN and OUT
            double maxInDbh = plot.TreeList?.Any() == true ? plot.TreeList.Max(t => t.Dbh) : 0;
            double maxOutDbh = plot.outList?.Any() == true ? plot.outList.Max(o => o.Dbh) : 0;
            double maxDbh = Math.Max(maxInDbh, maxOutDbh);

            if (maxDbh <= 0) return 0.0;

            // Pass the largest stem DBH to get the outermost perimeter checked
            return IsTreeIn(maxDbh, plotParameter, isFixedRadius: false, slope);
        }
    }
    
}

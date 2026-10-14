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
            double slopeDecimal = slope/ 100.0;
            double scf = Math.Sqrt(1.0 + (slopeDecimal * slopeDecimal));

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
    }
    
}

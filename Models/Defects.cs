using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOBWEB_TEST.Models
{
    public  class Defects
    {
        public int treeID { get; set; }
        public int ID { get; set; }
        public string? Description { get; set; }

        // Raw gyro angles for the math
        public double BaseAngle { get; set; }
        public double TopAngle { get; set; }

        // The final result (no raw distance stored here)
        public double CalculatedHeight { get; set; }

        public int RotationNumber { get; set; } = 0;
        public double topHeight { get; set; }
        public double bottomHeight { get; set; }
    }
}

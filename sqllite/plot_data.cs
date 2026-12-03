using SQLite;

namespace MOBWEB_TEST.sqllite
{
    [Table("plot_data")]
    public class plot_data
    {

        [Column("parent_stand_id")]
        [Indexed]
        public int ParentStandId { get; set; }

         
        [PrimaryKey, AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [Column("date_last_entry")]
        public DateTime Date { get; set; }

        [Column("plot_latitude")]
        public float Latitude { get; set; }

        [Column("plot_longitude")]
        public float Longitude { get; set; }

        [Column("plot_aspect(degrees)")]
        public double Aspect { get; set; }

        [Column("plot_slope(degrees)")]
        public double Slope { get; set; }


        [Column("plot_image_filepath")]
        public string ImagePath { get; set; } = string.Empty;

        [Column("most_mesic_tree_species")]
        public string MostMesicTreeSpecies { get; set; } = string.Empty;

        [Column("most_mesic_bush_species")]
        public string MostMesicBushSpecies { get; set; } = string.Empty;

        // Cruiser-confirmed plot habitat type (IE catalog FVS code); null until confirmed.
        [Column("habitat_fvs_code")]
        public int? HabitatFvsCode { get; set; }

        // Name of the cruiser-confirmed plot habitat type (e.g. PIPO/ABUV); empty until confirmed.
        [Column("habitat_type")]
        public string HabitatType { get; set; } = string.Empty;

        [Column("habitat_notes")]
        public string HabitatNotes { get; set; } = string.Empty;

        [Column("plot_top")]
        public int plotTop { get; set; }

        [Column("plot_prep")]
        public int prep { get; set; }

        [Column("plot_number")] 
        public int PlotNumber { get; set; }

        [Column("elevation")]
        public double elevation { get; set; }


        [Column("planned_latitude")]
        public double PlannedLatitude { get; set; }

        [Column("planned_longitude")]
        public double PlannedLongitude { get; set; }

        [Column("plot_size")]
        public double size { get; set; } //baf or radius

        [Column("is_fixed_plot")]
        public bool IsFixedPlot { get; set; }              // actual

        [Column("planned_size")] 
        public double PlannedSize { get; set; }             // as sent by the cruise

        [Column("planned_is_fixed_plot")] 
        public bool PlannedIsFixedPlot { get; set; }

    }
}

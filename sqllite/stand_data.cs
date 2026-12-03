using SQLite;

namespace MOBWEB_TEST.sqllite
{
    [Table ("stand_data")]
    public class stand_data
    {

        [Column("parent_parcel_id")]
        [Indexed]
        public int ParcelID { get; set; }

        [PrimaryKey,AutoIncrement]
        [Column("id")]
        public int Id { get; set; }

        [Column("date_last_entry")]
        public DateTime Date { get; set; }

        [Column("fvs_variant")]
        public string FvsVariant { get; set; } = string.Empty;

        [Column("site_index")]
        public string SiteIndex { get; set; } = string.Empty;

        // Planned habitat type as sent in the cruise package.
        [Column("habitat_type")]
        public string HabitatType { get; set; } = string.Empty;

        // Cruiser-confirmed stand habitat type (IE catalog FVS code) from closeout; null until confirmed.
        [Column("confirmed_habitat_fvs_code")]
        public int? ConfirmedHabitatFvsCode { get; set; }

        // Name of the cruiser-confirmed stand habitat type (e.g. PIPO/ABUV); empty until confirmed.
        [Column("confirmed_habitat_type")]
        public string ConfirmedHabitatType { get; set; } = string.Empty;

        [Column("habitat_notes")]
        public string HabitatNotes { get; set; } = string.Empty;

        [Column("acres")]
        public float Acres { get; set; }

        [Column("stand_name")] 
        public string StandName { get; set; } = "";

        [Column("source_table")] 
        public string SourceTable { get; set; } = "";

        [Column("source_object_id")] 
        public string SourceObjectId { get; set; } = "";

        [Column("plots_per_acre")] 
        public double PlotsPerAcre { get; set; }

        [Column("is_fixed_plot")] 
        public bool IsFixedPlot { get; set; }

    }
}

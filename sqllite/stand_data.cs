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

        [Column("habitat_type")]
        public string HabitatType { get; set; } = string.Empty;

        [Column("acres")]
        public float Acres { get; set; }


        public bool IsFixedPlot { get; set; }
    }
}

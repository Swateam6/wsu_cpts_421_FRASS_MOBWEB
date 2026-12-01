using SQLite;

namespace MOBWEB_TEST.sqllite
{
    [Table("cruise_data")]
    public class cruise_data
    {
        [PrimaryKey, AutoIncrement, Column("id")] 
        public int Id { get; set; }

        [Column("server_package_id")] 
        public string ServerPackageId { get; set; } = "";

        [Column("cruise_name")] 
        public string CruiseName { get; set; } = "";

        [Column("notes")] 
        public string Notes { get; set; } = "";

        [Column("date_sent")]
        public DateTime DateSent { get; set; }

        [Column("is_fixed_plot")] 
        public bool IsFixedPlot { get; set; }

        [Column("plot_size")]
        public double PlotSize { get; set; }   // BAF, or radius in ft

        [Column("min_dbh")] 
        public double MinDbh { get; set; }
    }
}
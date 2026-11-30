using SQLite;

namespace MOBWEB_TEST.sqllite
{
    [Table("outtree_data")]
    public class outtree_data
    {
        [Column("plot_id"), Indexed]
        public int plot_id { get; set; }


        [Column("id"), PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Column("rotationNumber")]
        public int rotationNumber { get; set; }


        [Column("species")]
        public string species { get; set; }

        [Column("dbh")]
        public float dbh { get; set; }
    }
}

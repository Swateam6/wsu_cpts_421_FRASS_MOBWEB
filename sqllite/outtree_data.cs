using SQLite;

namespace MOBWEB_TEST.sqllite
{
    [Table("outtree_data")]
    public class outtree_data
    {
        [Column("stand_id"), Indexed]
        public int stand_id { get; set; }


        [Column("id"), PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Column("speices")]
        public string speices { get; set; }

        [Column("dbh")]
        public float dbh { get; set; }
    }
}

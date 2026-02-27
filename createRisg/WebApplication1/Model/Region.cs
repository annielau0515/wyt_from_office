namespace createRisg.Model
{
    public partial class DBRegion
    {
        public int region_id { get; set; }
        public string region { get; set; }
        public int region_level { get; set; }
        public int parent_region_id { get; set; }
        public int seq_no { get; set; }
    }
}

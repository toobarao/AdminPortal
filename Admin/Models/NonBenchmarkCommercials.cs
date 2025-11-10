namespace Admin.Models
{
    public class NonBenchmarkCommercials
    {
        public int CaptionID { get; set; }
        public string CaptionName { get; set; }
        public int ChannelID { get; set; }
        public string ChannelName { get; set; }
        public int AdCount { get; set; }
        public string CommercialTypeName { get; set; }
        public Decimal Duration { get; set; } 
        public bool IsBenchMarked { get; set; }
    }
}

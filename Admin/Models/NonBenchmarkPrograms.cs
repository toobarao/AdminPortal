namespace Admin.Models
{
    public class NonBenchmarkPrograms
    {
        public int ProgramID { get; set; }
        public string ProgramName { get; set; }
        public int ChannelID { get; set; }
        public string ChannelName { get; set; }
        public int ProgCount { get; set; }
        public string ProgramTypeName { get; set; }
        public Decimal Duration { get; set; } // or string if it's stored as a varchar
        public bool IsBM { get; set; }
    }
}

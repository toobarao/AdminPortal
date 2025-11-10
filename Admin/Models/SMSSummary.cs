namespace Admin.Models
{
    public class SMSSummary
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int TVCSms { get; set; }
        public int CableSms { get; set; }
        public int TotalSms { get; set; }
    }
    public class SmsJob
    {
        public DateTime InsertDate { get; set; }
        public int JobsID { get; set; }
        public string Source { get; set; } // "TVC" or "Cable"
    }
}

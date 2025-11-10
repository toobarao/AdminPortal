namespace Admin.Models
{
    public class TVCAlert
    {
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public int CategoryID { get; set; }
        public string SubcategoryName { get; set; }
        public string CaptionName { get; set; }
        public int CaptionID { get; set; }
        public int Duration { get; set; } // Assuming SQL duration is stored as time
        public string InsertDate { get; set; }
        public TimeSpan StartTime { get; set; } // If this is a time-only field
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string TransmissionDate { get; set; }
        public TimeSpan VideoDuration { get; set; } // Assuming duration is stored as time
        public string ChannelName { get; set; }
        public string CommercialTypeName { get; set; }
        public string OperatorName { get; set; }
    }
}

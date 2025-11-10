namespace Admin.Models
{
    public class CompaignRelaunch
    {
        public int BrandID { get; set; }
        public string BrandName { get; set; }
        public int CaptionID { get; set; }
        public string CaptionName { get; set; }
        public string CommercialTypeName { get; set; }
        public string ChannelName { get; set; }
        public TimeSpan StartTime { get; set; }
      
        public int? MonthBrandIDs { get; set; }
        public int? MonthCaptioIDs { get; set; }
    }
}

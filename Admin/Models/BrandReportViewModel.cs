namespace Admin.Models
{
    public class BrandReportViewModel
    {
        public string BrandName { get; set; }
        public string CompanyName { get; set; }
        public string AgencyName { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
       
      
        public string Subcategory {  get; set; }
        public string Category {get; set; }
    }
    public class ProgramWithBMViewModel
    {
        public string ChannelName { get; set; }
        public string ProgramName { get; set; }
        public string ProgramTypeName { get; set; }
        public string CreatedDate { get; set; }
      

        public string CreatedBy { get; set; }
        public string BMBY { get; set; }
        public string BMDate { get; set; }
        public string Delays { get; set; }
    }
}

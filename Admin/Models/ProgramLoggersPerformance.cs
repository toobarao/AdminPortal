namespace Admin.Models
{
    public class ProgramLoggersPerformance
    {
        public string UserName { get; set; }                  
        public string WorkingStartTime { get; set; }          
        public string WorkingEndTime { get; set; }            
        public string WorkDuration { get; set; }              
        public int ScheduleCount { get; set; }                
        public int SegmentCount { get; set; }                 
        public int InsertID { get; set; }                     
        public decimal WorkSpeed { get; set; }
    }
}

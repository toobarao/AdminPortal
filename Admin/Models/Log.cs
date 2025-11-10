namespace Admin.Models
{
    public class Log
    {
        public int LogID { get; set; }              
        public ushort UserID { get; set; }          
        public string TableName { get; set; }       
        public int RecordID { get; set; }           
        public DateTime InsertDate { get; set; }    
        public string Status { get; set; }
    }
}

namespace Admin.Models
{
    public class KantaarLogsUploadStatus
    {

        public DateTime TransmissionDate { get; set; }
        public DateTime InsertDate { get; set; }
        public string TransmissionDateFormatted => TransmissionDate.ToString("yyyy-MM-dd");

        public string InsertDateFormatted => InsertDate.ToLocalTime().ToString("M/d/yyyy h:mm:ss tt");

        public int Difference { get; set; }
        public string Extract { get; set; }
        public string Upload { get; set; }
        public string DownloadRating { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }

    }
}

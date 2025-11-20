namespace WinITTask.Entity
{
    public class LogCustomerIngestion
    {
        public int id { get; set; }
        public string CustomerPayload { get; set; } 
        public string Status { get; set; }
        public string ProcessStatus { get; set; }
        public string? ReferenceId { get; set; }
        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
    }
}

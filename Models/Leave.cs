

namespace Server.Models
{
    public class Leave
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = String.Empty;
        public string Reason { get; set; } = String.Empty;

        public DateTime StartDate { get; set; }  
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Pending";
        
        public int? UserId { get; set; }
        public User? User { get; set; }

    }
}
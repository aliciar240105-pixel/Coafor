using System;

namespace Coafor.Mobile.Models
{
    public class Review
    {
        public int ID { get; set; }
        public int AppointmentID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

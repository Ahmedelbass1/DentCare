namespace DentCare.Models
{
    public class DoctorAppointment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!;   

        public DateTime StartTime { get; set; }
        public bool IsBooked { get; set; }
        public DateTime? BookedAt { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public byte[] RowVersion { get; set; } = default!; 
    }
}

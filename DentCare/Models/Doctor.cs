namespace DentCare.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Specialization { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string? PhotoUrl { get; set; }
        public List<DoctorAppointment> Appointments { get; set; } = new();
    }
}

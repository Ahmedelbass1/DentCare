namespace DentCare.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string NationalId { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        public List<DoctorAppointment> Appointments { get; set; } = new();
    }
}

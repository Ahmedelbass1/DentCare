using DentCare.Models;

namespace DentCare.ViewModels
{
    public class AvailableAppointmentsViewModel
    {
        public Doctor Doctor { get; set; } = default!;

        public List<DoctorAppointment> Appointments { get; set; } = new();
    }
}
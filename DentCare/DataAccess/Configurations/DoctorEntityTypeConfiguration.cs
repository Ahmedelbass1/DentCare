using DentCare.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentCare.DataAccess.Configurations
{
    public class DoctorEntityTypeConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder
                .Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(d => d.Specialization)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(d => d.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder
                .Property(d => d.PhotoUrl)
                .HasMaxLength(300);

            builder
                .HasData(
                    new Doctor { Id = 1, Name = "Dr. Ahmed Hassan", Specialization = "Dentist", PhoneNumber = "01000000001", PhotoUrl = "/img/team-1.jpg" },
                    new Doctor { Id = 2, Name = "Dr. Mona Ali", Specialization = "Cardiology", PhoneNumber = "01000000002", PhotoUrl = "/img/team-2.jpg" },
                    new Doctor { Id = 3, Name = "Dr. Omar Khaled", Specialization = "Dermatology", PhoneNumber = "01000000003", PhotoUrl = "/img/team-3.jpg" },
                    new Doctor { Id = 4, Name = "Dr. Sara Mahmoud", Specialization = "Pediatrics", PhoneNumber = "01000000004", PhotoUrl = "/img/team-4.jpg" },
                    new Doctor { Id = 5, Name = "Dr. Ahmed Ali", Specialization = "Ophthalmology", PhoneNumber = "01200011123", PhotoUrl = "/img/team-5.jpg" });
        }
    }
}
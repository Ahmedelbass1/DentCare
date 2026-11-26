using DentCare.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentCare.DataAccess.Configurations
{
    public class DoctorAppointmentEntityTypeConfiguration : IEntityTypeConfiguration<DoctorAppointment>
    {
        public void Configure(EntityTypeBuilder<DoctorAppointment> builder)
        {
         
            builder
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

        
            builder
                .HasOne(a => a.User)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Property(a => a.RowVersion)
                .IsRowVersion();

            
            builder
                .HasIndex(a => new { a.DoctorId, a.StartTime })
                .IsUnique();
        }
    }
}

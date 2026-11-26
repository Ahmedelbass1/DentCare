using DentCare.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentCare.DataAccess.Configurations
{
    public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder
                .Property(u => u.Id)
                .UseIdentityColumn();
            builder
                .Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder
                .Property(u => u.NationalId)
                .IsRequired()
                .HasMaxLength(14)
                .IsUnicode(false);

           
            builder
                .HasIndex(u => u.NationalId)
                .IsUnique();
            builder
                .Property(u => u.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11)
                .IsUnicode(false);
            builder
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();
        }
    }                                                            
}

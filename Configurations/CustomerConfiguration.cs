using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using G_ASP_NET_80_EFCore05.Models;

namespace G_ASP_NET_80_EFCore05.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(c => c.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(c => c.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(c => c.Address)
               .IsRequired()
               .HasMaxLength(250);

        builder.Property(c => c.DateOfBirth)
               .IsRequired()
               .HasColumnType("date");

        builder.Property(c => c.NationalId)
               .IsRequired()
               .HasMaxLength(20);

        builder.HasIndex(c => c.NationalId)
               .IsUnique();

        builder.Property(c => c.CustomerType)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(20);
    }
}

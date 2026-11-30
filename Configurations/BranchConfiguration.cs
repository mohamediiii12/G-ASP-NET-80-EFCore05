using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using G_ASP_NET_80_EFCore05.Models;

namespace G_ASP_NET_80_EFCore05.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Code);

        builder.Property(b => b.Code)
               .HasMaxLength(10);

        builder.Property(b => b.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(b => b.Address)
               .IsRequired()
               .HasMaxLength(250);

        builder.Property(b => b.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);
    }
}

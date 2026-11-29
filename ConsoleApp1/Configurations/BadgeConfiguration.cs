using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.Configurations
{
    internal class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.HasKey(b => b.UniqeNumber);
            builder.Property(b => b.IssuedDate)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(b => b.Tier)
                .IsRequired()
                .HasMaxLength(20);
        }
    }
}
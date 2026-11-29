using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.Configurations
{
    internal class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.HasKey(op => op.Id);
            builder.Property(op => op.Short_Biography)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(op => op.Web_Site_Link)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(op => op.LogoUrl)
                .HasMaxLength(200);
        }
    }
}
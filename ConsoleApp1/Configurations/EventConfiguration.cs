using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.Configurations
{
    internal class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasOne(e => e.organizer)
                .WithMany(a => a.Events)
                .HasForeignKey(e => e.OrganizerId);

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(e => e.description)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(e => e.StartDate)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.EndDate)
                .HasMaxLength(50);
            builder.Property(e => e.AttendeeMax)
                .IsRequired();
        }
    }
}
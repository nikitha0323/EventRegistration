using EventRegistration.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistration.Services.Data
{
    public class EventRegistrationContext : DbContext
    {
        public EventRegistrationContext(
            DbContextOptions<EventRegistrationContext> options)
            : base(options)
        {
        }

        public DbSet<Attendee> Attendees => Set<Attendee>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<EventType> EventTypes => Set<EventType>();
        public DbSet<AppConfiguration> Configurations => Set<AppConfiguration>();
        public DbSet<Venue> Venues => Set<Venue>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EventType>().HasData(
    new EventType { EventTypeId = 1, Name = "Workshop" },
    new EventType { EventTypeId = 2, Name = "Seminar" },
    new EventType { EventTypeId = 3, Name = "Conference" }
);

            modelBuilder.Entity<AppConfiguration>().HasData(
                new AppConfiguration
                {
                    AppConfigurationId = 1,
                    SettingName = "ApplicationName",
                    SettingValue = "Event Registration System"
                }
            );

            modelBuilder.Entity<Registration>()
                .HasKey(r => new { r.AttendeeId, r.EventId });

            modelBuilder.Entity<Registration>()
                .HasOne<Attendee>()
                .WithMany()
                .HasForeignKey(r => r.AttendeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Registration>()
                .HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Event>()
                .HasOne<EventType>()
                .WithMany()
                .HasForeignKey(e => e.EventTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
                .HasOne<Venue>()
                .WithMany()
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
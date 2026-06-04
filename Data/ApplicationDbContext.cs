using Microsoft.EntityFrameworkCore;
using EventEaseApp.Models;

namespace EventEaseApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; } = default!;
        public DbSet<Event> Events { get; set; } = default!;
        public DbSet<Booking> Bookings { get; set; } = default!;
        public DbSet<EventType> EventTypes { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data for EventTypes (Part 3 Requirement)
            modelBuilder.Entity<EventType>().HasData(
                new EventType { EventTypeID = 1, Name = "Conference" },
                new EventType { EventTypeID = 2, Name = "Wedding" },
                new EventType { EventTypeID = 3, Name = "Concert" },
                new EventType { EventTypeID = 4, Name = "Workshop" },
                new EventType { EventTypeID = 5, Name = "Corporate" }
            );

            // Configure Relationships
            modelBuilder.Entity<Event>()
                .HasOne(e => e.EventType)
                .WithMany(et => et.Events)
                .HasForeignKey(e => e.EventTypeID);
        }
    }
}

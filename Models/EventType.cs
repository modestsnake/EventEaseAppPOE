using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models
{
    /// <summary>
    /// Represents a lookup table for different types of events.
    /// Part 3 Requirement: Add a new EventType lookup table.
    /// </summary>
    public class EventType
    {
        public int EventTypeID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Event Type")]
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Event>? Events { get; set; }
    }
}

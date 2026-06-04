using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventEaseApp.Models
{
    /// <summary>
    /// ViewModel for the consolidated search and filtering view.
    /// Part 3 Requirement: Advanced filtering and user-friendly search.
    /// </summary>
    public class SearchViewModel
    {
        // Search Filters
        public string? SearchString { get; set; }
        public int? EventTypeID { get; set; }
        public int? VenueID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool OnlyAvailable { get; set; }

        // Results
        public List<Booking> Bookings { get; set; } = new List<Booking>();

        // Dropdown Lists
        public SelectList? EventTypes { get; set; }
        public SelectList? Venues { get; set; }
    }
}

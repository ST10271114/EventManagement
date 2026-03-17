using System;

namespace EventManagement.Models
{
    // This is a ViewModel: used only for the view
    public class BookingUserViewModel
    {
        public int BookingID { get; set; }      // Booking ID
        public DateTime BookingDate { get; set; } // Booking Date
        public string EventName { get; set; }   // Event Name (from Events table)
        public string VenueName { get; set; }   // Venue Name (from Venue table)
    }
}
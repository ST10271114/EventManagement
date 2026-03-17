using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models
{
    public class Bookings
    {
        [Key]

        [Required]
        [Display(Name = "Booking ID")]
        public int BookingID { get; set; }

        [Required]
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Event ID")]
        public int EventID { get; set; }

        [Display(Name = "Venue ID")]
        public int VenueID  { get; set; }
    }
}

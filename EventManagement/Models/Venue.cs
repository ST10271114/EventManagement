using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required]
        public string VenueName { get; set; }

        [Required]
        public string Location { get; set; }

        public int Capacity { get; set; }

        // OPTIONAL (for future / better marks)
        public string ImageUrl { get; set; }
    }
}
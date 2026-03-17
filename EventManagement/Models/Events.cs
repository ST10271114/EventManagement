using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models
{
    public class Events
    {


        [Key]

        [Required]
        [Display(Name = "Event ID")]
        public int EventID { get; set; }

        [Required]
        [Display(Name = "Venue ID")]
        public int VenueID { get; set; }

        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        [Display(Name = "Event Date")]
        public DateTime  Date { get; set; }

        [Display(Name = "Description")]
        public string  Description { get; set; }

    }

}


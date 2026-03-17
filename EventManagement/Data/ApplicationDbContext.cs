using Microsoft.EntityFrameworkCore;
using EventManagement.Models;

namespace EventManagement.Data

{

    public class ApplicationDBContext : DbContext

    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)


          : base(options)

        {
        }
        public DbSet<Venue> Venue { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Bookings> Bookings { get; set; }
    }
}

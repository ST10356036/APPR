using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace APPR.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<Disaster> Disasters { get; set; }
    }
}

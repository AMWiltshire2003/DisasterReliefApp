using DisasterReliefApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DisasterReliefApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<IncidentReport> Incidents { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        // public DbSet<ApplicationUser> Users { get; set; }

    }
}
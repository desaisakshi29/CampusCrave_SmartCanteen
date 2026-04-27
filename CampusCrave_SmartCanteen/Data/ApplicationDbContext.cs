using CampusCrave_SmartCanteen.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CampusCrave_SmartCanteen.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<StallOwner> StallOwners { get; set; }

        public DbSet<Stall> Stalls { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<MenuItem> MenuItems { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }
    }
}

using Inventory_BillingApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_BillingApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Organization>organizations{ get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}

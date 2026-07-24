using Microsoft.EntityFrameworkCore;
using WorkItemService.Models;

namespace WorkItemService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<WorkItem> WorkItems { get; set; }
    }
}

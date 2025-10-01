using Microsoft.EntityFrameworkCore;
using tasks_manager.Models;

namespace tasks_manager.Context
{
    public class OrganizatorContext : DbContext
    {
        public OrganizatorContext(DbContextOptions<OrganizatorContext> options) : base(options)
        {
        }

        public DbSet<tasks_manager.Models.Task> Tasks { get; set; } = null!;
    }
}
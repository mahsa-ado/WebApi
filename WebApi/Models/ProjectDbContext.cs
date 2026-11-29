using WebApi.Models.DomainModels.PersonAggregates;
using WebApi.Models.DomainModels.ProductAggregates;
using Microsoft.EntityFrameworkCore;


namespace WebApi.Models
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
           : base(options)
        {
        }

        public DbSet<Person> Person { get; set; }
        public DbSet<Product> Product { get; set; }
    }
}

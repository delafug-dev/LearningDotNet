using Microsoft.EntityFrameworkCore;
using LearningDotNet.Entities;

namespace LearningDotNet.Data
{
    public class AppDbContext : DbContext 
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<ProductEntity> Products { get; set; }

    }
}
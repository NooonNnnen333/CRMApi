using Microsoft.EntityFrameworkCore;
using WebApplication1.Entitys;

namespace WebApplication1
{
    public class CrmContext(DbContextOptions<CrmContext> options) : DbContext(options)
    {

        public DbSet<communication> Communications { get; set; }
        public DbSet<companies_clients> Companies_clients { get; set; }
        public DbSet<contacts> Contacts { get; set; }
        public DbSet<deals> Deals { get; set; }
        public DbSet<users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
        
        
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=127.0.0.1;Port=5432;Database=crmdb;Username=postgres;Password=postgres");
            }
        }
    }
}
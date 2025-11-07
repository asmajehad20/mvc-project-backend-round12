using kashop.Models;
using Microsoft.EntityFrameworkCore;

namespace kashop.Data
{
    public class ApplicationDbContext :DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=db31629.public.databaseasp.net; Database=db31629; User Id=db31629; Password=5Do@#8JmRn9_; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Mobiles" },
                new Category { Id = 2, Name = "Tablets" },
                new Category { Id = 3, Name = "Laptops" }
                ); 
        }
    }
}

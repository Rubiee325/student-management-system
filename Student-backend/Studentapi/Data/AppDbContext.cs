using Microsoft.EntityFrameworkCore;
using StudentApi.Models;

namespace StudentApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .Property(s => s.Email)
                .HasMaxLength(255);

            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .HasMaxLength(255);
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}

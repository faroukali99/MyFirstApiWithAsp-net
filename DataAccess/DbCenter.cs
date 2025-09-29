using Microsoft.EntityFrameworkCore;
using TestWebApi.Models;

namespace TestWebApi.DataAccess
{
    public class DbCenter : DbContext
    {
        public DbCenter(DbContextOptions<DbCenter> options) : base(options)
        {

        }
        // Define your DbSets (tables) here
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entity mappings here if needed
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.lastName).IsRequired();
            });
        }
    }


}

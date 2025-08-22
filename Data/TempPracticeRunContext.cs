using Microsoft.EntityFrameworkCore;
using TempPractice.Model;

namespace TempPractice.Data
{
    public class TempPracticeRunContext : DbContext
    {
        public TempPracticeRunContext(DbContextOptions<TempPracticeRunContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "John Doe", Age = 20 },
                new Student { Id = 2, Name = "Jane Smith", Age = 22 },
                new Student { Id = 3, Name = "Alice Johnson", Age = 19 },
                new Student { Id = 4, Name = "Bob Brown", Age = 21 }
                );

      
        }
        
         public DbSet<Student> Students { get; set; }

    }
}

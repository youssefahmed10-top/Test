using System.Reflection;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Presistence.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> option) : base (option)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<User>().HasData( 
                new User 
                {
                Id =1,
                Email = "yousssefahmed9@gmail.com" , 
                Password = "12345678910"
                }
            );
        }

        public DbSet<TaskItem> taskItems { get; set;}
        public DbSet<User> usres { get; set;}
    }
}

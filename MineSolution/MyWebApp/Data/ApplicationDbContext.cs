using Microsoft.EntityFrameworkCore;
using MyWebApp.Models;

namespace MyWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) //constructor to pass options to the base DbContext class, options means configuration settings like connection string, database provider, etc.
        {

        }
        public DbSet<Category> Categories { get; set; } //Creating a table named Categories in the database to store Category entities, DbSet represents a collection of entities of a specific type - Category in this case
        protected override void OnModelCreating(ModelBuilder modelBuilder) //overriding OnModelCreating method to configure the model using Fluent API
        {
            modelBuilder.Entity<Category>().HasData( //seeding initial data into the Categories table
                new Category { Id = 1, Name = "Action", DisplayOrder = 1 },
                new Category { Id = 2, Name = "SciFi", DisplayOrder = 2 },
                new Category { Id = 3, Name = "History", DisplayOrder = 3 },
                new Category { Id = 4, Name = "Drama", DisplayOrder = 4 }
            );
        }
    }
}
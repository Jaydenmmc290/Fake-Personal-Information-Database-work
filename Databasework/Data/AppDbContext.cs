using System;
using Microsoft.EntityFrameworkCore;
using Databasework.Models; 
using System.IO; // Added for Path.Combine

namespace Databasework.Data
{
    public class AppDbContext : DbContext
    {
        // Explicitly specify we want Models.Person
        public DbSet<Models.Person> People { get; set; }

        public AppDbContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
               //Explicit file path in user directory (current behavior)
                var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var dbPath = Path.Combine(userProfile, "PeopleDbEFCore.mdf");
                
                var connectionString = $@"Server=(localdb)\mssqllocaldb;AttachDbFilename={dbPath};Database=PeopleDbEFCore;Trusted_Connection=True;MultipleActiveResultSets=true";
                
                optionsBuilder.UseSqlServer(connectionString);
                
                
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Explicitly use Models.Person
            modelBuilder.Entity<Models.Person>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(e => e.Birthday)
                    .IsRequired();
                
                entity.Property(e => e.Email)
                    .HasMaxLength(200);
                
                entity.Property(e => e.Phone)
                    .HasMaxLength(50);
                
                entity.Property(e => e.Address)
                    .HasMaxLength(500);
                
                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETDATE()");
                
                entity.HasIndex(e => e.Email);
            });
        }
    }
}
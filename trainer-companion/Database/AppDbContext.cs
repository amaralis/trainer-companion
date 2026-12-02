using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IO;
using trainer_companion.Models;

namespace trainer_companion.Database
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Institution> Institutions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string appdatapath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appdataDirectory = Path.Combine(appdatapath, "trainer-companion");
            Directory.CreateDirectory(appdataDirectory); // Ensure the directory exists
            optionsBuilder
                .UseSqlite($"Data Source={appdataDirectory}\\trainer-companion.db")
                .LogTo(
                    message => Debug.WriteLine(message),
                    LogLevel.Information)
                .EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Note>()
                .Property(n => n.NoteContent)
                .HasMaxLength(2000);
        }
    }
}


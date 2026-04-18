using Agent_Web_App.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Agent_Web_App.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Agency> Agencies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Agency>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.AgencyName)
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(e => e.PlsAgencyNumber)
                      .HasMaxLength(100);

                entity.Property(e => e.HwidPls)
                      .HasMaxLength(100);

                entity.Property(e => e.Email)
                      .HasMaxLength(200);

                entity.Property(e => e.ContactNo)
                      .HasMaxLength(50);

                entity.Property(e => e.Status)
                      .HasMaxLength(100);

                entity.Property(e => e.Type)
                      .HasMaxLength(100);
            });
        }
    }
}

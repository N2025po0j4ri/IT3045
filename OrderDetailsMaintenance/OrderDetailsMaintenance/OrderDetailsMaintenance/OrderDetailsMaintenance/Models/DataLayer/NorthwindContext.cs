using System;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace OrderDetailsMaintenance.Models.DataLayer
{
    public partial class NorthwindContext : DbContext
    {
        // Nirupama Poojari
        public NorthwindContext()
        {
        }

        // Nirupama Poojari
        public NorthwindContext(DbContextOptions<NorthwindContext> options)
            : base(options)
        {
        }

        // Nirupama Poojari
        public virtual DbSet<Customers> Customers { get; set; }

        // Nirupama Poojari
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["Northwind"].ConnectionString);
            }
        }

        // Nirupama Poojari
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customers>(entity =>
            {
                entity.HasIndex(e => e.City)
                    .HasName("City");

                entity.HasIndex(e => e.CompanyName)
                    .HasName("CompanyName");

                entity.HasIndex(e => e.PostalCode)
                    .HasName("PostalCode");

                entity.HasIndex(e => e.Region)
                    .HasName("Region");

                entity.Property(e => e.CustomerId).IsFixedLength();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        // Nirupama Poojari
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

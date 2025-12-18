using Microsoft.EntityFrameworkCore;
using CarRental.Domain.Entities;

namespace CarRental.Data.Context
{
    public class CarRentalDbContext : DbContext
    {
        public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<MaintenanceAlert> MaintenanceAlerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations Vehicle - VehicleType
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.VehicleType)
                .WithMany(vt => vt.Vehicles)
                .HasForeignKey(v => v.VehicleTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration des relations Rental - Client
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Client)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration des relations Rental - Vehicle
            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.Rentals)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration des relations Payment - Rental (One-to-One)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Rental)
                .WithOne(r => r.Payment)
                .HasForeignKey<Payment>(p => p.RentalId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration des relations MaintenanceAlert - Vehicle
            modelBuilder.Entity<MaintenanceAlert>()
                .HasOne(m => m.Vehicle)
                .WithMany(v => v.MaintenanceAlerts)
                .HasForeignKey(m => m.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index uniques
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.RegistrationNumber)
                .IsUnique();

            // Seed data (données initiales)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Types de véhicules
            modelBuilder.Entity<VehicleType>().HasData(
                new VehicleType { VehicleTypeId = 1, Name = "Citadine", Description = "Petite voiture pour la ville" },
                new VehicleType { VehicleTypeId = 2, Name = "Berline", Description = "Confortable pour longs trajets" },
                new VehicleType { VehicleTypeId = 3, Name = "SUV", Description = "Spacieux et robuste" },
                new VehicleType { VehicleTypeId = 4, Name = "Utilitaire", Description = "Pour transport de marchandises" },
                new VehicleType { VehicleTypeId = 5, Name = "Luxe", Description = "Véhicules haut de gamme" }
            );
        }
    }
}
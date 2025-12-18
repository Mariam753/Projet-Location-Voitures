using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Domain.Entities
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [ForeignKey("VehicleType")]
        public int VehicleTypeId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Brand { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; }

        public int Year { get; set; }

        [Required]
        [MaxLength(20)]
        public string RegistrationNumber { get; set; }

        [MaxLength(50)]
        public string Color { get; set; }

        public int Seats { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyRate { get; set; }

        public bool IsAvailable { get; set; } = true;

        [MaxLength(500)]
        public string ImagePath { get; set; }

        public int Mileage { get; set; }

        public DateTime? LastMaintenanceDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string FullName => $"{Brand} {Model} ({Year})";

        // Navigation properties
        public virtual VehicleType VehicleType { get; set; }
        public virtual ICollection<Rental> Rentals { get; set; }
        public virtual ICollection<MaintenanceAlert> MaintenanceAlerts { get; set; }
    }
}
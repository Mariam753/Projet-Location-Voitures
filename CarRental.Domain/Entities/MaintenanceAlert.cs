using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarRental.Domain.Enums;

namespace CarRental.Domain.Entities
{
    public class MaintenanceAlert
    {
        [Key]
        public int AlertId { get; set; }

        [ForeignKey("Vehicle")]
        public int VehicleId { get; set; }

        public DateTime AlertDate { get; set; } = DateTime.Now;

        public MaintenanceType Type { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; }

        public bool IsResolved { get; set; } = false;

        public DateTime? ResolvedDate { get; set; }

        [MaxLength(500)]
        public string ResolutionNotes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Cost { get; set; }

        // Navigation properties
        public virtual Vehicle Vehicle { get; set; }
    }
}

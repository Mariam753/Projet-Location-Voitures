using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarRental.Domain.Enums;

namespace CarRental.Domain.Entities
{
    public class Rental
    {
        [Key]
        public int RentalId { get; set; }

        [ForeignKey("Client")]
        public int ClientId { get; set; }

        [ForeignKey("Vehicle")]
        public int VehicleId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public DateTime? ActualReturnDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public RentalStatus Status { get; set; } = RentalStatus.Pending;

        [MaxLength(1000)]
        public string QRCode { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string Notes { get; set; }

        public int DurationDays => (EndDate - StartDate).Days;

        // Navigation properties
        public virtual Client Client { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual Payment Payment { get; set; }
    }
}

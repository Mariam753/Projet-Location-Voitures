using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CarRental.Domain.Entities
{
    public class VehicleType
    {
        [Key]
        public int VehicleTypeId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        // Navigation properties
        public virtual ICollection<Vehicle> Vehicles { get; set; }
    }
}
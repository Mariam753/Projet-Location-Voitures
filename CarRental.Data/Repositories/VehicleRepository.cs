using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Data.Context;
using CarRental.Domain.Entities;
using CarRental.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories
{
    public class VehicleRepository : GenericRepository<Vehicle>, IVehicleRepository
    {
        private List<Vehicle>? vehicles;

        public VehicleRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Vehicle>> GetAvailableVehiclesAsync()
        {
            return await _dbSet
     .Include(v => v.VehicleType)
     .Where(v => v.IsAvailable)
     .OrderBy(v => (double)v.DailyRate)  // ← Ajoutez (double) ici
     .ToListAsync();
        }

        public async Task<IEnumerable<Vehicle>> GetVehiclesByTypeAsync(int typeId)
        {
            return await _dbSet
                .Include(v => v.VehicleType)
                .Where(v => v.VehicleTypeId == typeId)
                .ToListAsync();
            return vehicles ?? new List<Vehicle>();
        }

        public async Task<Vehicle> GetVehicleWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(v => v.VehicleType)
                .Include(v => v.Rentals)
                .Include(v => v.MaintenanceAlerts)
                .FirstOrDefaultAsync(v => v.VehicleId == id);
        }

        public async Task<IEnumerable<Vehicle>> SearchVehiclesAsync(string searchTerm)
        {
            return await _dbSet
                .Include(v => v.VehicleType)
                .Where(v => v.Brand.Contains(searchTerm) ||
                           v.Model.Contains(searchTerm) ||
                           v.RegistrationNumber.Contains(searchTerm) ||
                           v.VehicleType.Name.Contains(searchTerm))
                .ToListAsync();
        }

        public override async Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            return await _dbSet
                .Include(v => v.VehicleType)
                .OrderBy(v => v.Brand)
                .ThenBy(v => v.Model)
                .ToListAsync();
        }
    }
}

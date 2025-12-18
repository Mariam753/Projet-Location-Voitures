using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Data.Context;
using CarRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories
{
    public class MaintenanceAlertRepository : GenericRepository<MaintenanceAlert>
    {
        public MaintenanceAlertRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MaintenanceAlert>> GetUnresolvedAlertsAsync()
        {
            return await _dbSet
                .Include(m => m.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Where(m => !m.IsResolved)
                .OrderBy(m => m.AlertDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceAlert>> GetAlertsByVehicleAsync(int vehicleId)
        {
            return await _dbSet
                .Include(m => m.Vehicle)
                .Where(m => m.VehicleId == vehicleId)
                .OrderByDescending(m => m.AlertDate)
                .ToListAsync();
        }

        public override async Task<IEnumerable<MaintenanceAlert>> GetAllAsync()
        {
            return await _dbSet
                .Include(m => m.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .OrderByDescending(m => m.AlertDate)
                .ToListAsync();
        }
    }
}

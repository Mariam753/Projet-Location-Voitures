using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Data.Context;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories
{
    public class RentalRepository : GenericRepository<Rental>, IRentalRepository
    {
        public RentalRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Rental>> GetRentalsByClientAsync(int clientId)
        {
            return await _dbSet
                .Include(r => r.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Include(r => r.Client)
                .Include(r => r.Payment)
                .Where(r => r.ClientId == clientId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rental>> GetActiveRentalsAsync()
        {
            return await _dbSet
                .Include(r => r.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Include(r => r.Client)
                .Include(r => r.Payment)
                .Where(r => r.Status == RentalStatus.Active || r.Status == RentalStatus.Confirmed)
                .OrderBy(r => r.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rental>> GetRentalsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _dbSet
                .Include(r => r.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Include(r => r.Client)
                .Include(r => r.Payment)
                .Where(r => r.StartDate >= start && r.EndDate <= end)
                .OrderBy(r => r.StartDate)
                .ToListAsync();
        }

        public async Task<bool> IsVehicleAvailableAsync(int vehicleId, DateTime start, DateTime end)
        {
            return !await _dbSet.AnyAsync(r =>
                r.VehicleId == vehicleId &&
                r.Status != RentalStatus.Cancelled &&
                r.Status != RentalStatus.Completed &&
                ((r.StartDate <= start && r.EndDate >= start) ||
                 (r.StartDate <= end && r.EndDate >= end) ||
                 (r.StartDate >= start && r.EndDate <= end)));
        }

        public async Task<Rental> GetRentalWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Include(r => r.Client)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.RentalId == id);
        }

        public override async Task<IEnumerable<Rental>> GetAllAsync()
        {
            return await _dbSet
                .Include(r => r.Vehicle)
                    .ThenInclude(v => v.VehicleType)
                .Include(r => r.Client)
                .Include(r => r.Payment)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }
    }
}
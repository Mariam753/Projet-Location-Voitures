using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Data.Context;
using CarRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories
{
    public class VehicleTypeRepository : GenericRepository<VehicleType>
    {
        public VehicleTypeRepository(CarRentalDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<VehicleType>> GetAllAsync()
        {
            return await _dbSet
                .Include(vt => vt.Vehicles)
                .OrderBy(vt => vt.Name)
                .ToListAsync();
        }

        public async Task<VehicleType> GetTypeWithVehiclesAsync(int id)
        {
            return await _dbSet
                .Include(vt => vt.Vehicles)
                .FirstOrDefaultAsync(vt => vt.VehicleTypeId == id);
        }
    }
}
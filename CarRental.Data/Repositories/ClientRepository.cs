using System.Threading.Tasks;
using CarRental.Data.Context;
using CarRental.Domain.Entities;
using CarRental.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories
{
    public class ClientRepository : GenericRepository<Client>, IClientRepository
    {
        public ClientRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<Client> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Client> GetClientWithRentalsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Rentals)
                    .ThenInclude(r => r.Vehicle)
                        .ThenInclude(v => v.VehicleType)
                .Include(c => c.Rentals)
                    .ThenInclude(r => r.Payment)
                .FirstOrDefaultAsync(c => c.ClientId == id);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(c => c.Email == email);
        }
    }
}

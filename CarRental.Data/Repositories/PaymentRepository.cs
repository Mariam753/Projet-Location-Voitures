using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Data.Context;
using CarRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>
    {
        public PaymentRepository(CarRentalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByRentalAsync(int rentalId)
        {
            return await _dbSet
                .Include(p => p.Rental)
                    .ThenInclude(r => r.Client)
                .Include(p => p.Rental)
                    .ThenInclude(r => r.Vehicle)
                .Where(p => p.RentalId == rentalId)
                .ToListAsync();
        }

        public override async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Rental)
                    .ThenInclude(r => r.Client)
                .Include(p => p.Rental)
                    .ThenInclude(r => r.Vehicle)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }
    }
}

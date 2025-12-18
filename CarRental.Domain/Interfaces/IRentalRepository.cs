using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarRental.Domain.Entities;

namespace CarRental.Domain.Interfaces
{
    public interface IRentalRepository : IRepository<Rental>
    {
        Task<IEnumerable<Rental>> GetRentalsByClientAsync(int clientId);
        Task<IEnumerable<Rental>> GetActiveRentalsAsync();
        Task<IEnumerable<Rental>> GetRentalsByDateRangeAsync(DateTime start, DateTime end);
        Task<bool> IsVehicleAvailableAsync(int vehicleId, DateTime start, DateTime end);
        Task<Rental> GetRentalWithDetailsAsync(int id);
    }
}

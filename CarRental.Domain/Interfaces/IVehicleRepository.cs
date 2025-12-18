using System.Collections.Generic;
using System.Threading.Tasks;
using CarRental.Domain.Entities;

namespace CarRental.Domain.Interfaces
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        Task<IEnumerable<Vehicle>> GetAvailableVehiclesAsync();
        Task<IEnumerable<Vehicle>> GetVehiclesByTypeAsync(int typeId);
        Task<Vehicle> GetVehicleWithDetailsAsync(int id);
        Task<IEnumerable<Vehicle>> SearchVehiclesAsync(string searchTerm);
    }
}

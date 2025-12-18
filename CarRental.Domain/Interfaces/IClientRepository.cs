using System.Threading.Tasks;
using CarRental.Domain.Entities;

namespace CarRental.Domain.Interfaces
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client> GetByEmailAsync(string email);
        Task<Client> GetClientWithRentalsAsync(int id);
        Task<bool> EmailExistsAsync(string email);
    }
}
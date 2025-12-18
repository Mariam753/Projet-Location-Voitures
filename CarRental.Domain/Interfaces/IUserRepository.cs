using CarRental.Domain.Entities;
using CarRental.Domain.Interfaces;
using System.Threading.Tasks;
using CarRental.Domain.Entities;

namespace CarRental.Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<User> AuthenticateAsync(string email, string passwordHash);
        Task<bool> EmailExistsAsync(string email);
    }
}
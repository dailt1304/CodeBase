using Vivu.Domain.Entities;
using Vivu.Domain.Enums;

namespace Vivu.Domain.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> FindByEmailAsync(string email);
}
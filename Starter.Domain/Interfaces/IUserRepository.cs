// Starter.Domain/Interfaces/IUserRepository.cs
using Starter.Domain.Entities;

namespace Starter.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    // GetByIdAsync, GetAllAsync, AddAsync, UpdateAsync, DeleteAsync ← มาจาก IRepository<User>
}

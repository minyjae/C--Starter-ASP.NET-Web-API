// Starter.Infrastructure/Repositories/UserRepository.cs
using Microsoft.EntityFrameworkCore;
using Starter.Domain.Entities;
using Starter.Domain.Interfaces;
using Starter.Infrastructure.Data;

namespace Starter.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) {}

    public async Task<User?> GetByUsernameAsync(string username)
        => await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

    // GetByIdAsync, GetAllAsync, AddAsync, UpdateAsync, DeleteAsync ← inherited
}

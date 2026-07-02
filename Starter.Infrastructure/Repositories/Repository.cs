// Starter.Infrastructure/Repositories/Repository.cs
using Microsoft.EntityFrameworkCore;
using Starter.Domain.Entities;
using Starter.Domain.Interfaces;
using Starter.Infrastructure.Data;

namespace Starter.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
        => await _dbSet.FindAsync(id);

    public async Task<List<T>> GetAllAsync()
        => await _dbSet.ToListAsync();

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        entity.SetUpdatedAt();
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} {id} not found.");
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }
}

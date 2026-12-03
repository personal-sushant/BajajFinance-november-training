


using EO.Application.Contracts;
using EO.Dal;
using Microsoft.EntityFrameworkCore;
 

namespace PO.Repository;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{

    private readonly FlipkartDbContext _dbContext;

    public CommonRepository(FlipkartDbContext dbContext)
    {
        _dbContext = dbContext;
    }

   

    public async Task DeleteAsync(T item)
    {
        _dbContext.Set<T>().Remove(item);
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
    }

    public async Task<T> GetDetailsAsync(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    public async Task InsertAsync(T item)
    {
        await _dbContext.Set<T>().AddAsync(item);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(T item)
    {
         _dbContext.Entry(item).State = EntityState.Modified;
    }
}

using EO.Application.Contracts;

namespace EO.Application.Services;

 public abstract class CommonService<T> where T : class
{
    protected readonly ICommonRepository<T> _repository;

    protected CommonService(ICommonRepository<T> repository)
    {
        _repository = repository;
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<T> GetDetailsAsync(int id)
    {
        return await _repository.GetDetailsAsync(id);
    }

    public async Task<int> InsertAsync(T item)
    {
        await _repository.InsertAsync(item);
        return await _repository.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(T item)
    {
        await _repository.UpdateAsync(item);
        return await _repository.SaveChangesAsync();
    }

    public async Task<int> DeleteAsync(T item)
    {
        await _repository.DeleteAsync(item);
        return await _repository.SaveChangesAsync();
    }
}

using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class RoleService
{
    private readonly ICommonRepository<Role> _roleRepository;

    public RoleService(ICommonRepository<Role> roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public Task<List<Role>> GetAllAsync() => _roleRepository.GetAllAsync();

    public Task<Role?> GetByIdAsync(int id) => _roleRepository.GetByIdAsync(id);

    public Task<int> AddAsync(Role role) => _roleRepository.AddAsync(role);

    public Task<int> UpdateAsync(Role role) => _roleRepository.UpdateAsync(role);

    public Task<int> DeleteAsync(int id) => _roleRepository.DeleteAsync(id);
}

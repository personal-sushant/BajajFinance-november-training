using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class DepartmentService
{
    private readonly ICommonRepository<Department> _departmentRepository;

    public DepartmentService(ICommonRepository<Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public Task<List<Department>> GetAllAsync() => _departmentRepository.GetAllAsync();

    public Task<Department?> GetByIdAsync(int id) => _departmentRepository.GetByIdAsync(id);

    public async Task<Department> AddAsync(Department department)
    {
        department.Id = 0;
        department.Organization = null;
        department.Employees = null;

        await _departmentRepository.AddAsync(department);
        return department;
    }

    public async Task<Department?> UpdateAsync(int id, Department departmentRequest)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        if (department is null)
        {
            return null;
        }

        department.OrganizationId = departmentRequest.OrganizationId;
        department.Name = departmentRequest.Name;
        department.Code = departmentRequest.Code;

        await _departmentRepository.UpdateAsync(department);
        return department;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _departmentRepository.DeleteAsync(id) > 0;
    }
}

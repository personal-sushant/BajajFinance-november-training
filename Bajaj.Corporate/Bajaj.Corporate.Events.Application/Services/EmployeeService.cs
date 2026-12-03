using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class EmployeeService
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeeService(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public Task<List<Employee>> GetAllAsync() => _employeeRepository.GetAllAsync();

    public Task<Employee?> GetByIdAsync(int id) => _employeeRepository.GetByIdAsync(id);

    public async Task<Employee> AddAsync(Employee employee)
    {
        employee.Id = 0;
        employee.User = null;
        employee.Organization = null;
        employee.Department = null;
        employee.OrganizedEvents = null;
        employee.Registrations = null;
        employee.Feedbacks = null;

        await _employeeRepository.AddAsync(employee);
        return employee;
    }

    public async Task<Employee?> UpdateAsync(int id, Employee employeeRequest)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee is null)
        {
            return null;
        }

        employee.UserId = employeeRequest.UserId;
        employee.OrganizationId = employeeRequest.OrganizationId;
        employee.DepartmentId = employeeRequest.DepartmentId;
        employee.EmployeeCode = employeeRequest.EmployeeCode;
        employee.FullName = employeeRequest.FullName;
        employee.Designation = employeeRequest.Designation;
        employee.IsActive = employeeRequest.IsActive;

        await _employeeRepository.UpdateAsync(employee);
        return employee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _employeeRepository.DeleteAsync(id) > 0;
    }
}

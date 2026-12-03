using EO.Application.Contracts;
using EO.Entities;

namespace EO.Application.Services;

public class EmployeeService : CommonService<Employee>
{
    public EmployeeService(ICommonRepository<Employee> employeeRepo)
        : base(employeeRepo)
    {
    }
}


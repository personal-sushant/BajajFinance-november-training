
using EO.Application.Contracts;
using EO.Entities;

namespace EO.Application.Services;

public class CustomerService : CommonService<Customer>
{
    public CustomerService(ICommonRepository<Customer> repository)
        : base(repository)
    {
    }
}


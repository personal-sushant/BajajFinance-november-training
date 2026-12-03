using EO.Application.Contracts;
using EO.Application.Services;
using EO.Entities;

namespace EO.Services;

public class SupplierService : CommonService<Supplier>
{
    public SupplierService(ICommonRepository<Supplier> supplierRepo)
        : base(supplierRepo)
    {
    }
}

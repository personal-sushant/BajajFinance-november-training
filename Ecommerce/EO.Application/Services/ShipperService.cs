namespace EO.Application.Services;

 
using EO.Application.Contracts;
using  EO.Entities;

 

public class ShipperService : CommonService<Shipper>
{
    public ShipperService(ICommonRepository<Shipper> shipperRepo)
        : base(shipperRepo)
    {
    }
}
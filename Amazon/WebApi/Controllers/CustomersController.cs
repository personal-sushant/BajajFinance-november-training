using amazon.dal;
using amazon.domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly AmazonDbContext _dbContext;

    public CustomersController(AmazonDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await _dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.CustomerId)
            .ToListAsync(cancellationToken);

        return Ok(customers.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var customer = await _dbContext.Customers
            .AsNoTracking()
            .Where(c => c.CustomerId == id)
            .SingleOrDefaultAsync(cancellationToken);

        return customer is null ? NotFound() : Ok(ToResponse(customer));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create(
        CustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            ContactName = request.ContactName,
            Address = request.Address,
            City = request.City,
            Phone = request.Phone,
            Email = request.Email,
            Zipcode = request.Zipcode
        };

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, ToResponse(customer));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        CustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await _dbContext.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
            return NotFound();

        customer.ContactName = request.ContactName;
        customer.Address = request.Address;
        customer.City = request.City;
        customer.Phone = request.Phone;
        customer.Email = request.Email;
        customer.Zipcode = request.Zipcode;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var customer = await _dbContext.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
            return NotFound();

        _dbContext.Customers.Remove(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static CustomerResponse ToResponse(Customer customer) => new(
        customer.CustomerId,
        customer.ContactName,
        customer.Address,
        customer.City,
        customer.Phone,
        customer.Email,
        customer.Zipcode);
}

public sealed record CustomerRequest(
    string ContactName,
    string Address,
    string City,
    string Phone,
    string Email,
    int Zipcode);

public sealed record CustomerResponse(
    int CustomerId,
    string ContactName,
    string Address,
    string City,
    string Phone,
    string Email,
    int Zipcode);


using EO.Application.Contracts;
using EO.Application.Services;
using EO.Dal;
using EO.Entities;
using EO.Services;
using Microsoft.EntityFrameworkCore;
using PO.Repository;

var runId = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");

// 2. Create DbContext object
using var poDbContext = new FlipkartDbContext();

//// 3. Create repository
ICommonRepository<Customer> customerRepo =
    new CommonRepository<Customer>(poDbContext);

// 4. Create service object
CustomerService customerServiceDb =
    new CustomerService(customerRepo);

// 5. Insert customer
int result = await customerServiceDb.InsertAsync(new Customer()
{
    CustomerName = $"Demo Customer {runId}",
    Email = $"demo.customer.{runId}@example.com",
    PhoneNumber = "9000000001",
    Address = "Demo Street",
    City = "Pune",
    State = "Maharashtra",
    PostalCode = "411001"
});

Console.WriteLine($"Customer inserted: {result}");

// 6. Get all customers
var customers = await customerServiceDb.GetAllAsync();

// 7. Display customers
foreach (var customer in customers)
{
    Console.WriteLine(
        $"ID: {customer.CustomerId}, " +
        $"Name: {customer.CustomerName}, " +
        $"Email: {customer.Email}, " +
        $"City: {customer.City}"
    );
}



// 1. Create repository
ICommonRepository<Shipper> shipperRepo =
    new CommonRepository<Shipper>(poDbContext);

// 2. Create service object
ShipperService shipperServiceDb =
    new ShipperService(shipperRepo);

// 3. Insert shipper
int result1 = await shipperServiceDb.InsertAsync(new Shipper()
{
    ShipperName = $"Demo Shipper {runId}",
    PhoneNumber = "9000000002",
    Email = $"demo.shipper.{runId}@example.com"
});

Console.WriteLine($"Shipper inserted: {result1}");

// 4. Get all shippers
var shippers = await shipperServiceDb.GetAllAsync();

// 5. Display shippers
foreach (var shipper in shippers)
{
    Console.WriteLine(
        $"ID: {shipper.ShipperId}, " +
        $"Name: {shipper.ShipperName}, " +
        $"Phone: {shipper.PhoneNumber}, " +
        $"Email: {shipper.Email}"
    );
}




// 1. Create repository
ICommonRepository<Supplier> supplierRepo =
    new CommonRepository<Supplier>(poDbContext);

// 2. Create service object
SupplierService supplierServiceDb =
    new SupplierService(supplierRepo);

// 3. Insert supplier
var supplier = new Supplier()
{
    SupplierName = $"Demo Supplier {runId}",
    Email = $"demo.supplier.{runId}@example.com",
    PhoneNumber = "9000000003",
    Address = "Demo Supplier Street",
    City = "Mumbai"
};

int result2 = await supplierServiceDb.InsertAsync(supplier);

Console.WriteLine($"Supplier inserted: {result2}");

// 4. Get all suppliers
var suppliers = await supplierServiceDb.GetAllAsync();

// 5. Display suppliers
foreach (var supplier1 in suppliers)
{
    Console.WriteLine(
        $"ID: {supplier1.SupplierId}, " +
        $"Name: {supplier1.SupplierName}, " +
        $"Email: {supplier1.Email}, " +
        $"Phone: {supplier1.PhoneNumber}, " +
        $"Address: {supplier1.Address}, " +
        $"City: {supplier1.City}"
    );
}



//// 1. Create repository
ICommonRepository<Employee> employeeRepo =
    new CommonRepository<Employee>(poDbContext);

// 2. Create service object
EmployeeService employeeServiceDb =
    new EmployeeService(employeeRepo);

// 3. Insert employee
int result3 = await employeeServiceDb.InsertAsync(new Employee()
{
    FirstName = "Demo",
    LastName = $"Employee{runId}",
    Email = $"demo.employee.{runId}@example.com",
    PhoneNumber = "9000000004",
    Salary = 65000,
    JoiningDate = DateTime.Now,
    ManagerId = null
});

Console.WriteLine($"Employee inserted: {result3}");

// 4. Get all employees
var employees = await employeeServiceDb.GetAllAsync();

// 5. Display employees
foreach (var employee in employees)
{
    Console.WriteLine(
        $"ID: {employee.EmployeeId}, " +
        $"Name: {employee.FirstName} {employee.LastName}, " +
        $"Email: {employee.Email}, " +
        $"Phone: {employee.PhoneNumber}, " +
        $"Salary: {employee.Salary}, " +
        $"Joining Date: {employee.JoiningDate}, " +
        $"Manager ID: {employee.ManagerId}"
    );
}



ICommonRepository<Category> categoryRepo =
    new CommonRepository<Category>(poDbContext);

CategoryService categoryService =
    new CategoryService(categoryRepo);

// Insert
var category = new Category
{
    CategoryName = $"Demo Category {runId}",
    Description = "Dummy demonstration products"
};

int result4 = await categoryService.InsertAsync(category);

Console.WriteLine($"Rows affected: {result4}");

// Retrieve
var categories = await categoryService.GetAllAsync();

foreach (var category1 in categories)
{
    Console.WriteLine(
        $"{category1.CategoryId} | {category1.CategoryName} | {category1.Description}"
    );
}


ICommonRepository<Product> productRepo =
    new CommonRepository<Product>(poDbContext);

ProductService productService = new ProductService(productRepo);

// Insert
int result5 = await productService.InsertAsync(new Product
{
    ProductName = $"Demo Product {runId}",
    SKU = $"DEMO-{runId}",
    Description = "Dummy demonstration product",
    UnitPrice = 799.00m,
    StockQuantity = 25,
    CategoryId = category.CategoryId,
    SupplierId = supplier.SupplierId
});

Console.WriteLine($"Rows affected: {result5}");

// Get all
var products = await productService.GetAllAsync();

foreach (var product in products)
{
    Console.WriteLine(
        $"{product.ProductId} | {product.ProductName} | {product.SKU} | {product.UnitPrice} | {product.StockQuantity}"
    );
}
# Ecommerce

An ASP.NET Core MVC application targeting .NET 10. The solution contains the `WebApplication1` web UI, shared entity models, Entity Framework Core data access, application services, and the `EO.UI` console application.

 

### Initial requirement

Create a new PO order solution. Add Entity and DAL class libraries, then implement the following entities with required validations and relationships:

- Category
- Product
- Customer
- Supplier
- Shipper
- Order
- OrderDetails
- Invoice
- Employee

Create a new database using Entity Framework migration commands, including all entities and their relationships.

### Assignment 3: Extend Yesterday's Assignment

Extend yesterday's assignment by implementing the following architecture and functionality.

#### 1. Application architecture

Create the following projects:

- Application Layer
- Repository Layer
- Console UI
- Web UI

#### 2. Controllers

Create 9 controllers in the Web UI project. Each controller should handle the operations related to its respective entity.

#### 3. Required methods

Implement the following two methods for each entity:

1. **Select Single** - Retrieve a single record using its ID.
2. **Select All** - Retrieve all records.

#### 4. Implementation requirements

- Follow the Repository Pattern.
- Maintain proper separation of concerns between layers.
- Both the Console UI and Web UI must use the Application Layer.

## Projects

- `WebApplication1` (`EO.WebUI`) - ASP.NET Core MVC web application.
- `EO.Entities` - Domain entities such as Customer, Product, Order, and OrderDetails.
- `EO.Dal` - `FlipkartDbContext` and Entity Framework Core migrations.
- `EO.Repository` - Generic repository implementation.
- `EO.Application` - Repository contracts and application services.
- `EO.UI` - Console application that inserts sample data and displays records.

## Requirements

- Visual Studio 2026 or later.
- .NET 10 SDK.
- SQL Server Express with the `SQLEXPRESS` instance running.
- A `Flipkart` database with the project migrations applied.

The default database connection is configured in `WebApplication1/appsettings.json`:

```text
Server=SUSHANT96572D4\SQLEXPRESS;Database=Flipkart;Trusted_Connection=True;TrustServerCertificate=True;
```

Update this connection string if SQL Server is installed on a different server or instance.

## Run the web UI

1. Start SQL Server Express and make sure the `Flipkart` database is available.
2. Set `WebApplication1` (`EO.WebUI`) as the startup project.
3. Start the project with HTTPS from Visual Studio.
4. Open the HTTPS URL shown by Visual Studio, for example:

```text
https://localhost:7093
```

If a database query reports `Execution Timeout Expired`, verify that SQL Server Express is running, the server/instance name is correct, and the database is not blocked by another query or transaction.

## Web UI endpoints

The list actions return Razor views containing all records:

| Entity | URL |
|---|---|
| Categories | `/Category` |
| Customers | `/Customer` |
| Employees | `/Employee` |
| Products | `/Product` |
| Shippers | `/Shipper` |
| Suppliers | `/Supplier` |
| Orders | `/Order` |
| Order details | `/OrderDetail` |

The equivalent explicit list actions are:

```text
/Category/Index
/Customer/Index
/Employee/Index
/Product/Index
/Shipper/Index
/Supplier/Index
/Order/GetAllData
/OrderDetail/GetAllData
```

## Single-record endpoints

The single-record actions return a strongly typed `Details.cshtml` Razor view. Replace `1` with the required database ID.

| Entity | URL |
|---|---|
| Category | `/category/1` |
| Customer | `/customer/1` |
| Employee | `/employee/1` |
| Product | `/product/1` |
| Shipper | `/shipper/1` |
| Supplier | `/supplier/1` |
| Order | `/order/1` |
| Order detail | `/orderdetail/1` |
| Order detail alias | `/orderdetails/1` |

The explicit action format is also supported:

```text
/Category/GetById/1
/Customer/GetById/1
/Employee/GetById/1
/Product/GetById/1
/Shipper/GetById/1
/Supplier/GetById/1
/Order/GetById/1
/OrderDetail/GetById/1
```

If the requested ID does not exist, the controller returns HTTP 404.

## Order-detail route aliases

These routes are configured for order details:

```text
/orderdetails       # all order details
/orderdetails/1     # one order detail
/orderdtails        # compatibility alias for all order details
/orderdtails/1      # compatibility alias for one order detail
```

`/orderdtails` is retained as a compatibility alias for the earlier spelling. Prefer `/orderdetails`.

## Console sample data

`EO.UI/Program.cs` inserts unique dummy records for Customer, Shipper, Supplier, Employee, Category, and Product. A timestamp suffix is used so repeated runs do not reuse the original hardcoded values. The Product record uses the IDs generated for the newly inserted Category and Supplier.

Run the console project only when you intentionally want to insert sample data into the configured database.

## Response type

The current controller endpoints are MVC view endpoints, not REST JSON APIs. They return HTML Razor views using `View(...)`. For example, `/customer/1` renders `WebApplication1/Views/Customer/Details.cshtml`.

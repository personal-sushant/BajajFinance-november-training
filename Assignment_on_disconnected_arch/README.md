# Disconnected ADO.NET CRUD Assignment

This project demonstrates CRUD operations for an e-commerce database using the **disconnected ADO.NET model** in a .NET 10 console application.

## Assignment requirements

- Perform Create, Read, Update, and Delete operations for:
  - `Employees`
  - `Categories`
  - `Products`
- Define the appropriate relationships between the tables.
- Use five stored procedures to support the table operations.

## Technology stack

- .NET 10
- C#
- Microsoft.Data.SqlClient 7.1.2
- SQL Server / SQL Server Express
- ADO.NET disconnected objects:
  - `SqlDataAdapter`
  - `DataSet`
  - `DataTable`
  - `DataRow`
  - `SqlCommandBuilder`

## Disconnected approach

The application retrieves data into memory by calling `SqlDataAdapter.Fill`. CRUD changes are then made to the in-memory `DataTable`. Calling `SqlDataAdapter.Update` sends the inserted, updated, or deleted rows back to SQL Server after the connection is opened as required.

This approach separates the data manipulation work from the database connection and allows a group of changes to be submitted together.

## Database relationships

The expected relational design is:

```text
Employees 1 ────────< Products >──────── 1 Categories
```

Recommended foreign keys:

- `Products.CategoryId` references `Categories.CategoryId`.
- `Products.EmployeeId` references `Employees.EmployeeId`.

A product should not reference a category or employee that does not exist. Use foreign-key constraints in SQL Server to enforce referential integrity. When deleting a category or employee, first handle the related products or use an appropriate delete rule for the assignment's requirements.

## Recommended table columns

### Employees

| Column | Description |
| --- | --- |
| `EmployeeId` | Primary key, identity column |
| `EmployeeName` | Employee name |
| `Email` | Employee email address |
| `Phone` | Employee phone number |

### Categories

| Column | Description |
| --- | --- |
| `CategoryId` | Primary key, identity column |
| `CategoryName` | Category name |
| `Description` | Category description |

### Products

| Column | Description |
| --- | --- |
| `ProductId` | Primary key, identity column |
| `ProductName` | Product name |
| `Price` | Product price |
| `Stock` | Available quantity |
| `CategoryId` | Foreign key to `Categories` |
| `EmployeeId` | Foreign key to `Employees` |

Use the actual column definitions from the configured `ecommerce` database if they differ from this reference design.

## Stored procedure set

The five stored procedures used by the assignment should cover the common database operations. A suitable set is:

1. `usp_Employees_GetAll` - reads all employees.
2. `usp_Categories_GetAll` - reads all categories.
3. `usp_Products_GetAll` - reads products with their related category and employee information.
4. `usp_Product_Insert` - inserts a product and accepts its category and employee foreign keys.
5. `usp_Product_Update` - updates product details and its relationships.

The `SqlDataAdapter` commands can be configured to call these procedures for `SelectCommand`, `InsertCommand`, `UpdateCommand`, and `DeleteCommand` as needed. If all four CRUD operations must be explicitly represented by stored procedures for each table, extend the same naming convention with table-specific insert, update, and delete procedures.

## Running the project

1. Install the .NET 10 SDK and SQL Server or SQL Server Express.
2. Create or restore the `ecommerce` database and its `Employees`, `Categories`, and `Products` tables.
3. Configure the connection string in `Program2.cs` for the local SQL Server instance.
4. Confirm that the database user has permission to read and modify the three tables.
5. Build and run the project:

   ```powershell
   dotnet restore
   dotnet build
   dotnet run
   ```

The current sample entry point is `Program2.Main1`. If the project is run through the default console entry point, ensure the intended entry point is selected in the application code or project configuration.

## Important notes

- Do not commit credentials or machine-specific connection strings to source control. Prefer user secrets or environment variables for shared projects.
- `SqlCommandBuilder` can generate basic SQL commands for a simple single-table `SelectCommand`. For joins, stored procedures, or complex relationships, configure the adapter commands explicitly.
- A delete will fail when related products still reference the category or employee unless the related rows are handled first or the database relationship is configured with an appropriate cascade rule.

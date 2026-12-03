# Amazon E-Commerce Application

This solution contains an ASP.NET Core e-commerce application targeting .NET 10. It includes the MVC UI, Web API, application services, domain models, infrastructure, and data-access projects.

## Assignment Requirements

The following requirements were given for the e-commerce application:

1. Implement product caching.
2. Implement Razorpay payment integration.
3. Create a visually attractive cart page.
4. Display cart items as cards instead of a table.
5. Add plus and minus quantity buttons.
6. Keep the quantity between 1 and 10.
7. Use a default quantity of 1.
8. Add a delete button that removes only the selected cart item.
9. Implement a working cart button in the site navigation.
10. Create a beautiful cart view.
11. Implement cart checkout.
12. After successful payment, display the invoice.
13. Allow the customer to download the invoice as a PDF.
14. Design an attractive e-commerce home page inspired by modern e-commerce designs.
15. Add Fluent API configuration to the e-commerce project.
16. Display categories in an innovative and attractive way.
17. Design an attractive product details page.
18. Add product ratings to the product details page.
19. Display the actual price or MRP and discount.
20. Display prices using the Indian Rupee symbol (₹).
21. Implement product pagination.
22. Implement product sorting.
23. Implement product filtering based on the available product fields.
24. Make the pages responsive for mobile devices.

## Solution Projects

- `amazon.mvc.ui` - ASP.NET Core MVC user interface.
- `WebApi` - Web API project.
- `amazon.application` - Application services and contracts.
- `amazon.domain` - Domain entities and view models.
- `amazon.infrastructure` - Repository and infrastructure implementations.
- `amazon.dal` - Entity Framework Core database context and migrations.

## Running the Application

1. Open `Amazon.slnx` in Visual Studio.
2. Configure the SQL Server connection string in the appropriate `appsettings` file.
3. Configure Razorpay test credentials using user secrets or environment variables:
   - `Razorpay:KeyId`
   - `Razorpay:KeySecret`
4. Run the required database migrations.
5. Set `amazon.mvc.ui` as the startup project.
6. Start the application over HTTPS.

Do not commit real payment credentials, connection strings, passwords, or other secrets to source control.

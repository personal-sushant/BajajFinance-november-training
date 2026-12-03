 
using amazon.domain;
using amazon.mvc.ui.Areas.Carts.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using amazon.dal;
using amazon.application.Services;

namespace amazon.mvc.ui.Areas.Carts.Controllers;

[Area("Carts")]
public class HomeController : Controller
{
    private readonly CartService _cartService;
    private readonly CartItemsService _cartItemsService;
    private readonly CommonQueriesService _commonQueriesService;
    private readonly AmazonDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private const int MinQty = 1;
    private const int MaxQty = 10;

    public HomeController(
        CartService cartService,
        CartItemsService cartItemsService,
        CommonQueriesService commonQueriesService,
        AmazonDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _cartService = cartService;
        _cartItemsService = cartItemsService;
        _commonQueriesService = commonQueriesService;
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<IActionResult> YourCart()
    {

        var myCartItems = await _commonQueriesService.GetYourCartItemsAsync(Convert.ToInt32(HttpContext.Session.GetInt32("CartId")));
        return View(myCartItems);
    }
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, int size = 7)
    {
        if (HttpContext.Session.GetInt32("CartId") == null)
        {
            Cart cart = new Cart()
            {
                CartDate = DateTime.Now,
                CustomerId = 1
            };
            await _cartService.CreateNewCart(cart);
            HttpContext.Session.SetInt32("CartId", cart.CartId);
        }
        CartItem cartItem = new CartItem()
        {
            CartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId")),
            ProductId = productId,
            Quantity = quantity,
            Size = size
        };
        int result = await _cartItemsService.AddNewCartItem(cartItem);
        if (result > 0)
        {
            return RedirectToAction("YourCart");
        }
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Checkout()
    {
        var cartId = HttpContext.Session.GetInt32("CartId");
        if (cartId == null)
            return RedirectToAction(nameof(YourCart));

        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId.Value);
        if (items.Count == 0)
            return RedirectToAction(nameof(YourCart));

        var (subtotal, cgst, sgst, total) = CalculateTotals(items);

        string razorpayOrderId;
        try
        {
            razorpayOrderId = await CreateRazorpayOrderAsync(total);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or JsonException)
        {
            TempData["CartMessage"] = "We could not start the payment. Please try again in a moment.";
            return RedirectToAction(nameof(YourCart));
        }

        HttpContext.Session.SetString("RazorpayOrderId", razorpayOrderId);
        HttpContext.Session.SetString("RazorpayOrderAmount", total.ToString("0.00", CultureInfo.InvariantCulture));

        return View(new CheckoutViewModel
        {
            RazorpayKeyId = _configuration["Razorpay:KeyId"] ?? string.Empty,
            RazorpayOrderId = razorpayOrderId,
            AmountInPaise = ToPaise(total),
            Subtotal = subtotal,
            Cgst = cgst,
            Sgst = sgst,
            Total = total,
            Email = User.Identity?.Name ?? string.Empty
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPayment(
        string razorpayPaymentId,
        string razorpayOrderId,
        string razorpaySignature,
        BillingInputModel billing)
    {
        if (string.IsNullOrWhiteSpace(razorpayPaymentId) ||
            string.IsNullOrWhiteSpace(razorpayOrderId) ||
            string.IsNullOrWhiteSpace(razorpaySignature))
            return BadRequest("Payment details are missing.");

        if (!ModelState.IsValid)
            return View("Checkout", await RebuildCheckoutViewModelAsync());

        var expectedOrderId = HttpContext.Session.GetString("RazorpayOrderId");
        if (string.IsNullOrWhiteSpace(expectedOrderId) || expectedOrderId != razorpayOrderId)
            return BadRequest("The Razorpay order is not associated with this checkout session.");

        var secret = _configuration["Razorpay:KeySecret"];
        if (string.IsNullOrWhiteSpace(secret) || !VerifyRazorpaySignature(razorpayOrderId, razorpayPaymentId, razorpaySignature, secret))
            return BadRequest("Payment verification failed.");

        var cartId = HttpContext.Session.GetInt32("CartId");
        if (cartId == null)
            return RedirectToAction(nameof(YourCart));

        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId.Value);
        if (items.Count == 0)
            return RedirectToAction(nameof(YourCart));

        var (subtotal, cgst, sgst, total) = CalculateTotals(items);

        // The cart must still match what the customer was charged for.
        var paidAmount = HttpContext.Session.GetString("RazorpayOrderAmount");
        if (paidAmount != total.ToString("0.00", CultureInfo.InvariantCulture))
            return BadRequest("The cart changed after the payment was started. Please contact support for a refund or retry.");

        // Idempotency: a refresh / double submit must not create a second order.
        var existing = await _dbContext.Orders.FirstOrDefaultAsync(o => o.RazorpayPaymentId == razorpayPaymentId);
        if (existing != null)
            return RedirectToAction(nameof(OrderConfirmation), new { id = existing.OrderId });

        var order = new Order
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? string.Empty,
            CustomerEmail = User.Identity?.Name ?? string.Empty,
            Status = "Paid",
            DeliveryStatus = "Pending",
            RazorpayOrderId = razorpayOrderId,
            RazorpayPaymentId = razorpayPaymentId,
            BillingName = billing.Name,
            BillingAddress = billing.Address,
            BillingCity = billing.City,
            BillingState = billing.State,
            BillingPostalCode = billing.PostalCode,
            Subtotal = subtotal,
            Cgst = cgst,
            Sgst = sgst,
            Total = total,
            Items = items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                Size = item.Size,
                UnitPrice = ToMoney(item.Price),
                DiscountPercent = item.Discount,
                LineTotal = ToMoney(item.TotalPrice)
            }).ToList()
        };

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        var cartItems = await _cartItemsService.GetCartItemsByCartId(cartId.Value);
        foreach (var cartItem in cartItems)
            await _cartItemsService.RemoveCartItem(cartItem.CartItemId);

        HttpContext.Session.Remove("CartId");
        HttpContext.Session.Remove("RazorpayOrderId");
        HttpContext.Session.Remove("RazorpayOrderAmount");

        return RedirectToAction(nameof(OrderConfirmation), new { id = order.OrderId });
    }

    [Authorize]
    public async Task<IActionResult> OrderConfirmation(int id)
    {
        var order = await GetOwnedOrderAsync(id);
        return order == null ? NotFound() : View(order);
    }

    [Authorize]
    public async Task<IActionResult> DownloadInvoice(int id)
    {
        var order = await GetOwnedOrderAsync(id);
        if (order == null)
            return NotFound();

        var seller = _configuration.GetSection("GstInvoice");
        var inr = CultureInfo.GetCultureInfo("en-IN");
        var cgstRate = seller.GetValue<decimal>("CgstRate", 9m);
        var sgstRate = seller.GetValue<decimal>("SgstRate", 9m);
        var bytes = Document.Create(document => document.Page(page =>
        {
            page.Margin(40);
            page.Header().Column(column =>
            {
                column.Item().Text(seller["SellerName"] ?? "Seller").FontSize(20).Bold();
                column.Item().Text($"GSTIN: {seller["SellerGstin"] ?? "Not configured"}");
                column.Item().Text(seller["SellerAddress"] ?? string.Empty);
                column.Item().Text("TAX INVOICE").FontSize(16).Bold();
            });
            page.Content().Column(column =>
            {
                column.Spacing(10);
                column.Item().Text($"Invoice: INV-{order.OrderId:D6}");
                column.Item().Text($"Date: {order.OrderDateUtc.ToLocalTime():dd MMM yyyy}");
                column.Item().Text($"Bill to: {order.BillingName}, {order.BillingAddress}, {order.BillingCity}, {order.BillingState} - {order.BillingPostalCode}");
                column.Item().Text($"Email: {order.CustomerEmail}");
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(4);
                        columns.ConstantColumn(50);
                        columns.ConstantColumn(80);
                        columns.ConstantColumn(90);
                    });
                    table.Header(header =>
                    {
                        header.Cell().Text("Item").Bold();
                        header.Cell().Text("Qty").Bold();
                        header.Cell().Text("Rate").Bold();
                        header.Cell().Text("Amount").Bold();
                    });
                    foreach (var item in order.Items)
                    {
                        table.Cell().Text($"{item.ProductName} (Size {item.Size})");
                        table.Cell().Text(item.Quantity.ToString());
                        table.Cell().Text(item.UnitPrice.ToString("C", inr));
                        table.Cell().Text(item.LineTotal.ToString("C", inr));
                    }
                });
                column.Item().AlignRight().Text($"Subtotal: {order.Subtotal.ToString("C", inr)}");
                column.Item().AlignRight().Text($"CGST ({cgstRate:0.##}%): {order.Cgst.ToString("C", inr)}");
                column.Item().AlignRight().Text($"SGST ({sgstRate:0.##}%): {order.Sgst.ToString("C", inr)}");
                column.Item().AlignRight().Text($"Total: {order.Total.ToString("C", inr)}").Bold();
                column.Item().Text($"Razorpay payment: {order.RazorpayPaymentId}");
            });
            page.Footer().AlignCenter().Text("Thank you for your purchase.");
        })).GeneratePdf();

        return File(bytes, "application/pdf", $"invoice-{order.OrderId:D6}.pdf");
    }

    private async Task<string> CreateRazorpayOrderAsync(decimal amount)
    {
        var keyId = _configuration["Razorpay:KeyId"];
        var secret = _configuration["Razorpay:KeySecret"];
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(secret) || keyId.Contains("replace_me"))
            throw new InvalidOperationException("Configure Razorpay:KeyId and Razorpay:KeySecret before checkout.");

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
        var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{secret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", auth);
        request.Content = JsonContent.Create(new { amount = ToPaise(amount), currency = "INR", receipt = $"cart-{Guid.NewGuid():N}" });
        using var response = await _httpClientFactory.CreateClient().SendAsync(request);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("id").GetString()!;
    }

    private async Task<CheckoutViewModel> RebuildCheckoutViewModelAsync()
    {
        var cartId = HttpContext.Session.GetInt32("CartId") ?? 0;
        var items = await _commonQueriesService.GetYourCartItemsAsync(cartId);
        var (subtotal, cgst, sgst, _) = CalculateTotals(items);
        return new CheckoutViewModel
        {
            RazorpayKeyId = _configuration["Razorpay:KeyId"] ?? string.Empty,
            RazorpayOrderId = HttpContext.Session.GetString("RazorpayOrderId") ?? string.Empty,
            AmountInPaise = ToPaise(subtotal + cgst + sgst),
            Subtotal = subtotal, Cgst = cgst, Sgst = sgst, Total = subtotal + cgst + sgst,
            Email = User.Identity?.Name ?? string.Empty
        };
    }

    private async Task<Order?> GetOwnedOrderAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name;
        return await _dbContext.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);
    }

    private static bool VerifyRazorpaySignature(string orderId, string paymentId, string? signature, string secret)
    {
        if (string.IsNullOrWhiteSpace(signature))
            return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var expected = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{orderId}|{paymentId}"))).ToLowerInvariant();
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature));
    }

    private (decimal Subtotal, decimal Cgst, decimal Sgst, decimal Total) CalculateTotals(IEnumerable<amazon.domain.ViewModels.YourCartVM> items)
    {
        var subtotal = items.Sum(item => ToMoney(item.TotalPrice));
        var gst = _configuration.GetSection("GstInvoice");
        var cgst = decimal.Round(subtotal * gst.GetValue<decimal>("CgstRate", 9m) / 100m, 2, MidpointRounding.AwayFromZero);
        var sgst = decimal.Round(subtotal * gst.GetValue<decimal>("SgstRate", 9m) / 100m, 2, MidpointRounding.AwayFromZero);
        return (subtotal, cgst, sgst, subtotal + cgst + sgst);
    }

    private static long ToPaise(decimal rupees) => (long)decimal.Round(rupees * 100m, 0, MidpointRounding.AwayFromZero);

    private static decimal ToMoney(double value) => decimal.Round((decimal)value, 2, MidpointRounding.AwayFromZero);
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        if (quantity < 1 || quantity > 10)
            return RedirectToAction(nameof(YourCart));

        var cartId = HttpContext.Session.GetInt32("CartId");
        if (cartId == null)
            return RedirectToAction(nameof(YourCart));

        var cartItems = await _cartItemsService.GetCartItemsByCartId(cartId.Value);
        var item = cartItems.FirstOrDefault(x => x.CartItemId == cartItemId);

        if (item == null)
            return NotFound();

        item.Quantity = quantity;

        await _cartItemsService.UpdateCartItem(item);

        return RedirectToAction(nameof(YourCart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return RedirectToAction(nameof(YourCart));

        var cartItems = await _cartItemsService.GetCartItemsByCartId(cartId.Value);

        var cartItem = cartItems.FirstOrDefault(ci => ci.CartItemId == id);

        if (cartItem == null)
            return NotFound();

        await _cartItemsService.RemoveCartItem(id);

        return RedirectToAction(nameof(YourCart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EmptyCart()
    {
        var cartId = HttpContext.Session.GetInt32("CartId");

        if (cartId == null)
            return RedirectToAction(nameof(YourCart));

        var cartItems = await _cartItemsService.GetCartItemsByCartId(cartId.Value);

        foreach (var item in cartItems)
        {
            await _cartItemsService.RemoveCartItem(item.CartItemId);
        }

        TempData["CartMessage"] = "Your cart is now empty.";

        return RedirectToAction(nameof(YourCart));
    }

}

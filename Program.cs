using System.Globalization;
using ECommerceSalesAnalytics;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-IN");

List<Order> orders = new()
{
    new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
    new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
    new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
    new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
    new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
    new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
};

Console.WriteLine("==================================");
Console.WriteLine("   E-COMMERCE SALES ANALYTICS");
Console.WriteLine("==================================");

// 1. Retrieve delivered orders using LINQ.
var deliveredOrders = orders
    .Where(order => order.IsDelivered)
    .OrderBy(order => order.OrderId)
    .ToList();

Console.WriteLine("\n1. DELIVERED ORDERS");
deliveredOrders.ForEach(order =>
    Console.WriteLine($"Order {order.OrderId} | {order.CustomerName} | {order.Category} | {order.TotalAmount:C}"));

// 2. Retrieve orders that are not yet delivered.
var pendingOrders = orders
    .Where(order => !order.IsDelivered)
    .OrderBy(order => order.OrderId)
    .ToList();

Console.WriteLine("\n2. PENDING ORDERS");
pendingOrders.ForEach(order =>
    Console.WriteLine($"Order {order.OrderId} | {order.CustomerName} | {order.Category} | {order.TotalAmount:C}"));

// 3. Calculate total sales value.
decimal totalSales = orders.Sum(order => order.TotalAmount);
Console.WriteLine($"\n3. TOTAL SALES: {totalSales:C}");

// 4. Calculate the average order value.
decimal averageOrderValue = orders.Average(order => order.TotalAmount);
Console.WriteLine($"\n4. AVERAGE ORDER VALUE: {averageOrderValue:C}");

// 5. Group orders by category and calculate category-wise sales.
var categorySummary = orders
    .GroupBy(order => order.Category)
    .Select(group => new
    {
        Category = group.Key,
        OrderCount = group.Count(),
        TotalSales = group.Sum(order => order.TotalAmount)
    })
    .OrderByDescending(item => item.TotalSales)
    .ToList();

Console.WriteLine("\n5. CATEGORY-WISE SALES");
categorySummary.ForEach(item =>
    Console.WriteLine($"{item.Category} | Orders: {item.OrderCount} | Sales: {item.TotalSales:C}"));

// 6. Find the highest-value order.
var highestValueOrder = orders
    .OrderByDescending(order => order.TotalAmount)
    .First();

Console.WriteLine("\n6. HIGHEST-VALUE ORDER");
Console.WriteLine($"Order {highestValueOrder.OrderId} | {highestValueOrder.CustomerName} | {highestValueOrder.TotalAmount:C}");

// 7. Count delivered and pending orders using LINQ.
int deliveredCount = orders.Count(order => order.IsDelivered);
int pendingCount = orders.Count(order => !order.IsDelivered);

Console.WriteLine("\n7. ORDER STATUS SUMMARY");
Console.WriteLine($"Delivered orders: {deliveredCount}");
Console.WriteLine($"Pending orders: {pendingCount}");

Console.WriteLine("\nAnalytics completed successfully.");

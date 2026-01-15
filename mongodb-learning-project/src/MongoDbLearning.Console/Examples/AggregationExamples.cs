using MongoDB.Bson;
using MongoDB.Driver;
using MongoDbLearning.Core.Entities;
using MongoDbLearning.Infrastructure.Data;

namespace MongoDbLearning.Console.Examples;

/// <summary>
/// Aggregation Examples - MongoDB's powerful data processing pipeline.
/// Run with: dotnet run --project src/MongoDbLearning.Console -- aggregation
/// </summary>
public class AggregationExamples
{
    private readonly MongoDbContext _context;

    public AggregationExamples(MongoDbContext context)
    {
        _context = context;
    }

    public async Task RunAllExamplesAsync()
    {
        System.Console.WriteLine("═══════════════════════════════════════");
        System.Console.WriteLine(" MONGODB AGGREGATION FRAMEWORK DEMO");
        System.Console.WriteLine("═══════════════════════════════════════\n");

        await GroupByExampleAsync();
        await MonthlyRevenueAsync();
        await TopProductsAsync();
        await LookupExampleAsync();

        System.Console.WriteLine("\n✅ All aggregation examples completed!");
    }

    /// <summary>
    /// GROUP BY equivalent - Revenue by status
    /// SQL: SELECT Status, SUM(TotalAmount), COUNT(*) FROM Orders GROUP BY Status
    /// </summary>
    private async Task GroupByExampleAsync()
    {
        System.Console.WriteLine("── $group: Revenue by Status ──");
        System.Console.WriteLine("   SQL: SELECT Status, SUM(TotalAmount) FROM Orders GROUP BY Status\n");

        var pipeline = new[]
        {
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$status" },
                { "totalRevenue", new BsonDocument("$sum", "$totalAmount") },
                { "count", new BsonDocument("$sum", 1) }
            }),
            new BsonDocument("$sort", new BsonDocument("totalRevenue", -1))
        };

        var results = await _context.Orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
        
        foreach (var r in results)
        {
            System.Console.WriteLine($"   {r["_id"]}: ₹{r["totalRevenue"]:N0} ({r["count"]} orders)");
        }
        System.Console.WriteLine();
    }

    /// <summary>
    /// Monthly revenue with date operators
    /// </summary>
    private async Task MonthlyRevenueAsync()
    {
        System.Console.WriteLine("── $group with $month: Monthly Revenue ──\n");

        var pipeline = new[]
        {
            new BsonDocument("$match", new BsonDocument("status", new BsonDocument("$ne", "Cancelled"))),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", new BsonDocument
                    {
                        { "year", new BsonDocument("$year", "$createdAt") },
                        { "month", new BsonDocument("$month", "$createdAt") }
                    }
                },
                { "revenue", new BsonDocument("$sum", "$totalAmount") },
                { "orders", new BsonDocument("$sum", 1) }
            }),
            new BsonDocument("$sort", new BsonDocument("_id.year", -1))
        };

        var results = await _context.Orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
        
        foreach (var r in results.Take(6))
        {
            var id = r["_id"].AsBsonDocument;
            System.Console.WriteLine($"   {id["year"]}/{id["month"]:D2}: ₹{r["revenue"]:N0} ({r["orders"]} orders)");
        }
        System.Console.WriteLine();
    }

    /// <summary>
    /// $unwind - Flatten arrays and aggregate
    /// Top selling products from embedded order items
    /// </summary>
    private async Task TopProductsAsync()
    {
        System.Console.WriteLine("── $unwind: Top Selling Products ──\n");

        var pipeline = new[]
        {
            new BsonDocument("$unwind", "$items"),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$items.name" },
                { "totalQty", new BsonDocument("$sum", "$items.quantity") },
                { "revenue", new BsonDocument("$sum", "$items.subtotal") }
            }),
            new BsonDocument("$sort", new BsonDocument("totalQty", -1)),
            new BsonDocument("$limit", 5)
        };

        var results = await _context.Orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
        
        System.Console.WriteLine("   Product                  | Qty  | Revenue");
        System.Console.WriteLine("   ─────────────────────────|──────|──────────");
        foreach (var r in results)
        {
            var name = r["_id"].ToString()?.PadRight(25) ?? "";
            System.Console.WriteLine($"   {name}| {r["totalQty"],-4} | ₹{r["revenue"]:N0}");
        }
        System.Console.WriteLine();
    }

    /// <summary>
    /// $lookup - JOIN equivalent
    /// Join orders with customer details
    /// </summary>
    private async Task LookupExampleAsync()
    {
        System.Console.WriteLine("── $lookup: JOIN Orders with Customers ──");
        System.Console.WriteLine("   SQL: SELECT * FROM Orders o JOIN Customers c ON o.CustomerId = c.Id\n");

        var pipeline = new[]
        {
            new BsonDocument("$limit", 3),
            new BsonDocument("$lookup", new BsonDocument
            {
                { "from", "customers" },
                { "localField", "customerId" },
                { "foreignField", "_id" },
                { "as", "customerDetails" }
            }),
            new BsonDocument("$unwind", "$customerDetails"),
            new BsonDocument("$project", new BsonDocument
            {
                { "orderNumber", 1 },
                { "totalAmount", 1 },
                { "customerName", "$customerDetails.name" },
                { "customerEmail", "$customerDetails.email" }
            })
        };

        var results = await _context.Orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
        
        foreach (var r in results)
        {
            System.Console.WriteLine($"   {r["orderNumber"]}: ₹{r["totalAmount"]} - {r.GetValue("customerName", "N/A")}");
        }
        System.Console.WriteLine();
    }
}

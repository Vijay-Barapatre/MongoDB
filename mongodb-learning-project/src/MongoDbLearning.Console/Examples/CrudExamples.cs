using MongoDB.Bson;
using MongoDB.Driver;
using MongoDbLearning.Core.Entities;
using MongoDbLearning.Infrastructure.Data;

namespace MongoDbLearning.Console.Examples;

/// <summary>
/// CRUD Examples - Demonstrates all CRUD operations.
/// Run with: dotnet run --project src/MongoDbLearning.Console -- crud
/// </summary>
public class CrudExamples
{
    private readonly MongoDbContext _context;

    public CrudExamples(MongoDbContext context)
    {
        _context = context;
    }

    public async Task RunAllExamplesAsync()
    {
        System.Console.WriteLine("═══════════════════════════════════════");
        System.Console.WriteLine(" MONGODB CRUD OPERATIONS DEMO");
        System.Console.WriteLine("═══════════════════════════════════════\n");

        await CreateExamplesAsync();
        await ReadExamplesAsync();
        await UpdateExamplesAsync();
        await DeleteExamplesAsync();

        System.Console.WriteLine("\n✅ All CRUD examples completed!");
    }

    private async Task CreateExamplesAsync()
    {
        System.Console.WriteLine("── CREATE OPERATIONS ──\n");

        // Insert One
        System.Console.WriteLine("📝 Insert Single Document");
        var newCustomer = new Customer
        {
            Name = "Demo Customer",
            Email = $"demo_{DateTime.Now.Ticks}@example.com",
            Phone = "+91-99999-99999"
        };
        await _context.Customers.InsertOneAsync(newCustomer);
        System.Console.WriteLine($"   Created: {newCustomer.Id}\n");

        // Insert Many
        System.Console.WriteLine("📝 Insert Multiple Documents");
        var products = new List<Product>
        {
            new() { Sku = $"D-{DateTime.Now.Ticks}-1", Name = "Demo 1", Category = "Demo", Price = 100, Stock = 10 },
            new() { Sku = $"D-{DateTime.Now.Ticks}-2", Name = "Demo 2", Category = "Demo", Price = 200, Stock = 20 }
        };
        await _context.Products.InsertManyAsync(products);
        System.Console.WriteLine($"   Inserted {products.Count} products\n");
    }

    private async Task ReadExamplesAsync()
    {
        System.Console.WriteLine("── READ OPERATIONS ──\n");

        // Find with filter
        System.Console.WriteLine("🔍 Find by City");
        var filter = Builders<Customer>.Filter.Eq("address.city", "Mumbai");
        var customers = await _context.Customers.Find(filter).ToListAsync();
        System.Console.WriteLine($"   Mumbai customers: {customers.Count}\n");

        // Find with greater than
        System.Console.WriteLine("🔍 Orders above ₹10,000");
        var orderFilter = Builders<Order>.Filter.Gte(o => o.TotalAmount, 10000);
        var orders = await _context.Orders.Find(orderFilter).Limit(5).ToListAsync();
        System.Console.WriteLine($"   Found: {orders.Count} orders\n");

        // Pagination
        System.Console.WriteLine("🔍 Pagination Example");
        var page = await _context.Customers.Find(_ => true).Skip(0).Limit(5).ToListAsync();
        System.Console.WriteLine($"   Page 1: {page.Count} customers\n");
    }

    private async Task UpdateExamplesAsync()
    {
        System.Console.WriteLine("── UPDATE OPERATIONS ──\n");

        // Update one field
        System.Console.WriteLine("✏️ Partial Update ($set)");
        var customer = await _context.Customers.Find(_ => true).FirstOrDefaultAsync();
        if (customer != null)
        {
            var filter = Builders<Customer>.Filter.Eq(c => c.Id, customer.Id);
            var update = Builders<Customer>.Update.Set(c => c.Phone, "+91-00000-00000");
            await _context.Customers.UpdateOneAsync(filter, update);
            System.Console.WriteLine($"   Updated phone for {customer.Name}\n");
        }

        // Update order status
        System.Console.WriteLine("✏️ Update Order Status");
        var order = await _context.Orders.Find(o => o.Status == OrderStatus.Pending).FirstOrDefaultAsync();
        if (order != null)
        {
            var filter = Builders<Order>.Filter.Eq(o => o.Id, order.Id);
            var update = Builders<Order>.Update.Set(o => o.Status, OrderStatus.Confirmed);
            await _context.Orders.UpdateOneAsync(filter, update);
            System.Console.WriteLine($"   {order.OrderNumber}: Pending → Confirmed\n");
        }
    }

    private async Task DeleteExamplesAsync()
    {
        System.Console.WriteLine("── DELETE OPERATIONS ──\n");

        // Soft delete
        System.Console.WriteLine("🗑️ Soft Delete");
        var temp = new Customer { Name = "Temp", Email = $"temp_{DateTime.Now.Ticks}@test.com" };
        await _context.Customers.InsertOneAsync(temp);
        
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, temp.Id);
        var update = Builders<Customer>.Update.Set(c => c.IsActive, false);
        await _context.Customers.UpdateOneAsync(filter, update);
        System.Console.WriteLine($"   Soft deleted: {temp.Id}\n");

        // Hard delete
        System.Console.WriteLine("🗑️ Hard Delete");
        await _context.Customers.DeleteOneAsync(filter);
        System.Console.WriteLine($"   Permanently deleted\n");
    }
}

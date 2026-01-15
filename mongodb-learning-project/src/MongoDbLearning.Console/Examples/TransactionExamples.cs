using MongoDB.Driver;
using MongoDbLearning.Core.Entities;
using MongoDbLearning.Infrastructure.Data;

namespace MongoDbLearning.Console.Examples;

/// <summary>
/// Transaction Examples - ACID transactions in MongoDB.
/// Requires replica set (single node replica set works).
/// Run with: dotnet run --project src/MongoDbLearning.Console -- transactions
/// </summary>
public class TransactionExamples
{
    private readonly MongoDbContext _context;

    public TransactionExamples(MongoDbContext context)
    {
        _context = context;
    }

    public async Task RunAllExamplesAsync()
    {
        System.Console.WriteLine("═══════════════════════════════════════");
        System.Console.WriteLine(" MONGODB TRANSACTIONS DEMO");
        System.Console.WriteLine("═══════════════════════════════════════\n");

        await PlaceOrderWithTransactionAsync();
        await SimulateRollbackAsync();

        System.Console.WriteLine("\n✅ Transaction examples completed!");
    }

    /// <summary>
    /// Place order with transaction - creates order and updates inventory atomically.
    /// If any operation fails, entire transaction rolls back.
    /// </summary>
    private async Task PlaceOrderWithTransactionAsync()
    {
        System.Console.WriteLine("── Place Order (Transaction) ──\n");
        System.Console.WriteLine("   Operations: 1) Create order  2) Update inventory");
        System.Console.WriteLine("   Both succeed or both fail!\n");

        // Get a product with stock
        var product = await _context.Products.Find(p => p.Stock > 0).FirstOrDefaultAsync();
        var customer = await _context.Customers.Find(c => c.IsActive).FirstOrDefaultAsync();

        if (product == null || customer == null)
        {
            System.Console.WriteLine("   ⚠️ Need products and customers. Run 'seed' first.\n");
            return;
        }

        try
        {
            using var session = await _context.Client.StartSessionAsync();
            
            session.StartTransaction();

            try
            {
                // 1. Create order
                var order = new Order
                {
                    OrderNumber = $"TXN-{DateTime.Now:yyyyMMddHHmmss}",
                    CustomerId = customer.Id!,
                    CustomerName = customer.Name,
                    Items = new List<OrderItem>
                    {
                        new()
                        {
                            ProductId = product.Id!,
                            Sku = product.Sku,
                            Name = product.Name,
                            Quantity = 1,
                            Price = product.Price,
                            Subtotal = product.Price
                        }
                    },
                    TotalAmount = product.Price,
                    Status = OrderStatus.Confirmed
                };

                await _context.Orders.InsertOneAsync(session, order);
                System.Console.WriteLine($"   ✓ Created order: {order.OrderNumber}");

                // 2. Update inventory
                var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
                var update = Builders<Product>.Update.Inc(p => p.Stock, -1);
                await _context.Products.UpdateOneAsync(session, filter, update);
                System.Console.WriteLine($"   ✓ Updated stock: {product.Stock} → {product.Stock - 1}");

                // Commit transaction
                await session.CommitTransactionAsync();
                System.Console.WriteLine("   ✅ Transaction committed!\n");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync();
                System.Console.WriteLine($"   ❌ Transaction aborted: {ex.Message}\n");
            }
        }
        catch (NotSupportedException)
        {
            System.Console.WriteLine("   ⚠️ Transactions require replica set.");
            System.Console.WriteLine("   Run: mongod --replSet rs0\n");
        }
    }

    /// <summary>
    /// Simulate a transaction rollback scenario.
    /// </summary>
    private async Task SimulateRollbackAsync()
    {
        System.Console.WriteLine("── Simulate Rollback ──\n");
        System.Console.WriteLine("   Scenario: Create order but fail on inventory update\n");

        try
        {
            using var session = await _context.Client.StartSessionAsync();
            
            session.StartTransaction();

            try
            {
                // Create order
                var order = new Order
                {
                    OrderNumber = $"FAIL-{DateTime.Now.Ticks}",
                    CustomerId = "000000000000000000000000", // Valid ObjectId format
                    CustomerName = "Test",
                    Items = new List<OrderItem>(),
                    TotalAmount = 0
                };

                await _context.Orders.InsertOneAsync(session, order);
                System.Console.WriteLine($"   ✓ Order created (will be rolled back)");

                // Simulate failure
                throw new Exception("Simulated inventory update failure!");
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync();
                System.Console.WriteLine($"   ❌ Rolled back: {ex.Message}");
                System.Console.WriteLine("   ✓ Order was NOT persisted\n");
            }
        }
        catch (NotSupportedException)
        {
            System.Console.WriteLine("   ⚠️ Transactions require replica set.\n");
        }
    }
}

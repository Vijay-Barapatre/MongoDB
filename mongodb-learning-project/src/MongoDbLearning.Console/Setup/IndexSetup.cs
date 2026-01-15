using MongoDB.Driver;
using MongoDbLearning.Infrastructure.Data;

namespace MongoDbLearning.Console.Setup;

/// <summary>
/// Index Setup - Creates database indexes for optimal performance.
/// 
/// Key Learning Points:
/// 1. Indexes speed up queries but slow down writes
/// 2. Choose indexes based on query patterns
/// 3. Compound index order matters!
/// 4. TTL indexes auto-delete expired documents
/// 
/// Run with: dotnet run --project src/MongoDbLearning.Console -- indexes
/// </summary>
public class IndexSetup
{
    private readonly MongoDbContext _context;

    public IndexSetup(MongoDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates all recommended indexes.
    /// </summary>
    public async Task CreateAllIndexesAsync()
    {
        System.Console.WriteLine("📇 Creating database indexes...\n");

        await CreateCustomerIndexesAsync();
        await CreateProductIndexesAsync();
        await CreateOrderIndexesAsync();
        await CreateAuditLogIndexesAsync();

        System.Console.WriteLine("\n✅ All indexes created successfully!");
        System.Console.WriteLine("   Use db.collection.getIndexes() in mongosh to verify");
    }

    /// <summary>
    /// Creates indexes on customers collection.
    /// 
    /// mongosh equivalent:
    /// db.customers.createIndex({ email: 1 }, { unique: true })
    /// db.customers.createIndex({ "address.city": 1 })
    /// db.customers.createIndex({ isActive: 1 })
    /// </summary>
    private async Task CreateCustomerIndexesAsync()
    {
        System.Console.WriteLine("👤 Creating customer indexes...");

        try
        {
            // Unique index on email - ensures no duplicate emails
            // SQL Equivalent: CREATE UNIQUE INDEX IX_Customers_Email ON Customers(Email)
            var emailIndex = new CreateIndexModel<Core.Entities.Customer>(
                Builders<Core.Entities.Customer>.IndexKeys.Ascending(c => c.Email),
                new CreateIndexOptions { Unique = true, Name = "idx_email_unique" }
            );

            // Index on city for location-based queries
            // MongoDB can index nested fields directly!
            var cityIndex = new CreateIndexModel<Core.Entities.Customer>(
                Builders<Core.Entities.Customer>.IndexKeys.Ascending("address.city"),
                new CreateIndexOptions { Name = "idx_address_city" }
            );

            // Index on isActive for soft-delete queries
            var activeIndex = new CreateIndexModel<Core.Entities.Customer>(
                Builders<Core.Entities.Customer>.IndexKeys.Ascending(c => c.IsActive),
                new CreateIndexOptions { Name = "idx_isActive" }
            );

            await _context.Customers.Indexes.CreateManyAsync(new[] { emailIndex, cityIndex, activeIndex });
            System.Console.WriteLine("   ✅ Customer indexes created");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"   ⚠️ Warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates indexes on products collection.
    /// 
    /// mongosh equivalent:
    /// db.products.createIndex({ sku: 1 }, { unique: true })
    /// db.products.createIndex({ category: 1, price: 1 })
    /// db.products.createIndex({ tags: 1 })  // Multi-key index
    /// db.products.createIndex({ name: "text", description: "text" })  // Text index
    /// </summary>
    private async Task CreateProductIndexesAsync()
    {
        System.Console.WriteLine("📦 Creating product indexes...");

        try
        {
            // Unique index on SKU
            var skuIndex = new CreateIndexModel<Core.Entities.Product>(
                Builders<Core.Entities.Product>.IndexKeys.Ascending(p => p.Sku),
                new CreateIndexOptions { Unique = true, Name = "idx_sku_unique" }
            );

            // Compound index for category + price queries
            // ORDER MATTERS! This supports:
            // - { category: "Electronics" }
            // - { category: "Electronics", price: { $gt: 1000 } }
            // But NOT efficiently: { price: { $gt: 1000 } } alone
            var categoryPriceIndex = new CreateIndexModel<Core.Entities.Product>(
                Builders<Core.Entities.Product>.IndexKeys
                    .Ascending(p => p.Category)
                    .Ascending(p => p.Price),
                new CreateIndexOptions { Name = "idx_category_price" }
            );

            // Multi-key index on tags array
            // MongoDB automatically creates multi-key index for array fields
            // Allows efficient queries like: { tags: "electronics" }
            var tagsIndex = new CreateIndexModel<Core.Entities.Product>(
                Builders<Core.Entities.Product>.IndexKeys.Ascending(p => p.Tags),
                new CreateIndexOptions { Name = "idx_tags" }
            );

            // Text index for full-text search
            // Only ONE text index allowed per collection!
            var textIndex = new CreateIndexModel<Core.Entities.Product>(
                Builders<Core.Entities.Product>.IndexKeys
                    .Text(p => p.Name)
                    .Text(p => p.Description),
                new CreateIndexOptions { Name = "idx_text_search" }
            );

            await _context.Products.Indexes.CreateManyAsync(new[] { skuIndex, categoryPriceIndex, tagsIndex, textIndex });
            System.Console.WriteLine("   ✅ Product indexes created");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"   ⚠️ Warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates indexes on orders collection.
    /// 
    /// mongosh equivalent:
    /// db.orders.createIndex({ orderNumber: 1 }, { unique: true })
    /// db.orders.createIndex({ customerId: 1 })
    /// db.orders.createIndex({ status: 1, createdAt: -1 })
    /// db.orders.createIndex({ "items.productId": 1 })
    /// </summary>
    private async Task CreateOrderIndexesAsync()
    {
        System.Console.WriteLine("🛒 Creating order indexes...");

        try
        {
            // Unique index on order number
            var orderNumberIndex = new CreateIndexModel<Core.Entities.Order>(
                Builders<Core.Entities.Order>.IndexKeys.Ascending(o => o.OrderNumber),
                new CreateIndexOptions { Unique = true, Name = "idx_orderNumber_unique" }
            );

            // Index on customerId for "Get orders by customer" queries
            var customerIdIndex = new CreateIndexModel<Core.Entities.Order>(
                Builders<Core.Entities.Order>.IndexKeys.Ascending(o => o.CustomerId),
                new CreateIndexOptions { Name = "idx_customerId" }
            );

            // Compound index for status + date queries
            // Supports: Get pending orders sorted by date
            // Descending on createdAt for "most recent first" queries
            var statusDateIndex = new CreateIndexModel<Core.Entities.Order>(
                Builders<Core.Entities.Order>.IndexKeys
                    .Ascending(o => o.Status)
                    .Descending(o => o.CreatedAt),
                new CreateIndexOptions { Name = "idx_status_createdAt" }
            );

            // Index on embedded array field
            // Allows efficient "find orders containing product X" queries
            var itemProductIndex = new CreateIndexModel<Core.Entities.Order>(
                Builders<Core.Entities.Order>.IndexKeys.Ascending("items.productId"),
                new CreateIndexOptions { Name = "idx_items_productId" }
            );

            // Index on totalAmount for "high value orders" queries
            var amountIndex = new CreateIndexModel<Core.Entities.Order>(
                Builders<Core.Entities.Order>.IndexKeys.Descending(o => o.TotalAmount),
                new CreateIndexOptions { Name = "idx_totalAmount_desc" }
            );

            await _context.Orders.Indexes.CreateManyAsync(new[] 
            { 
                orderNumberIndex, customerIdIndex, statusDateIndex, 
                itemProductIndex, amountIndex 
            });
            System.Console.WriteLine("   ✅ Order indexes created");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"   ⚠️ Warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates indexes on audit_logs collection.
    /// 
    /// TTL Index - Automatically deletes expired documents!
    /// 
    /// mongosh equivalent:
    /// db.audit_logs.createIndex({ expiresAt: 1 }, { expireAfterSeconds: 0 })
    /// db.audit_logs.createIndex({ action: 1, timestamp: -1 })
    /// </summary>
    private async Task CreateAuditLogIndexesAsync()
    {
        System.Console.WriteLine("📋 Creating audit log indexes...");

        try
        {
            // TTL Index - The magic of auto-expiring documents!
            // MongoDB deletes documents when their expiresAt field value is in the past
            // expireAfterSeconds: 0 means "delete when expiresAt time is reached"
            var ttlIndex = new CreateIndexModel<Core.Entities.AuditLog>(
                Builders<Core.Entities.AuditLog>.IndexKeys.Ascending(a => a.ExpiresAt),
                new CreateIndexOptions 
                { 
                    Name = "idx_expiresAt_ttl",
                    ExpireAfter = TimeSpan.Zero  // Delete when expiresAt is reached
                }
            );

            // Compound index for action + timestamp queries
            var actionTimestampIndex = new CreateIndexModel<Core.Entities.AuditLog>(
                Builders<Core.Entities.AuditLog>.IndexKeys
                    .Ascending(a => a.Action)
                    .Descending(a => a.Timestamp),
                new CreateIndexOptions { Name = "idx_action_timestamp" }
            );

            // Index on collection field
            var collectionIndex = new CreateIndexModel<Core.Entities.AuditLog>(
                Builders<Core.Entities.AuditLog>.IndexKeys.Ascending(a => a.Collection),
                new CreateIndexOptions { Name = "idx_collection" }
            );

            await _context.AuditLogs.Indexes.CreateManyAsync(new[] { ttlIndex, actionTimestampIndex, collectionIndex });
            System.Console.WriteLine("   ✅ Audit log indexes created (including TTL index)");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"   ⚠️ Warning: {ex.Message}");
        }
    }

    /// <summary>
    /// Lists all indexes in the database.
    /// </summary>
    public async Task ListAllIndexesAsync()
    {
        System.Console.WriteLine("📇 Listing all indexes...\n");

        System.Console.WriteLine("=== Customers Collection ===");
        var customerIndexes = await _context.Customers.Indexes.ListAsync();
        await customerIndexes.ForEachAsync(index => 
            System.Console.WriteLine($"   {index["name"]}: {index["key"]}"));

        System.Console.WriteLine("\n=== Products Collection ===");
        var productIndexes = await _context.Products.Indexes.ListAsync();
        await productIndexes.ForEachAsync(index => 
            System.Console.WriteLine($"   {index["name"]}: {index["key"]}"));

        System.Console.WriteLine("\n=== Orders Collection ===");
        var orderIndexes = await _context.Orders.Indexes.ListAsync();
        await orderIndexes.ForEachAsync(index => 
            System.Console.WriteLine($"   {index["name"]}: {index["key"]}"));

        System.Console.WriteLine("\n=== Audit Logs Collection ===");
        var auditLogIndexes = await _context.AuditLogs.Indexes.ListAsync();
        await auditLogIndexes.ForEachAsync(index => 
            System.Console.WriteLine($"   {index["name"]}: {index["key"]}"));
    }
}

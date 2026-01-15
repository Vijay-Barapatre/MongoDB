using MongoDB.Bson;
using MongoDB.Driver;
using MongoDbLearning.Core.Entities;
using MongoDbLearning.Infrastructure.Data;

namespace MongoDbLearning.Console.Examples;

/// <summary>
/// Advanced MongoDB Operations - Complete Feature Coverage
/// 
/// This file demonstrates ALL MongoDB operators and advanced operations
/// with detailed explanations for developers coming from SQL background.
/// 
/// Topics Covered:
/// 1. Additional Update Operators ($addToSet, $unset, $rename, $min, $max, $mul)
/// 2. FindOneAndUpdate (Atomic Find + Modify)
/// 3. BulkWrite Operations (Mixed batch operations)
/// 4. Projection (Select specific fields)
/// 5. Distinct Values
/// 6. Exists and Type Queries
/// 7. Array Query Operators ($all, $size, $elemMatch)
/// 
/// Run with: dotnet run --project src/MongoDbLearning.Console -- advanced
/// </summary>
public class AdvancedOperationsExamples
{
    private readonly MongoDbContext _context;

    public AdvancedOperationsExamples(MongoDbContext context)
    {
        _context = context;
    }

    public async Task RunAllExamplesAsync()
    {
        System.Console.WriteLine("═══════════════════════════════════════════════════");
        System.Console.WriteLine(" MONGODB ADVANCED OPERATIONS - COMPLETE COVERAGE");
        System.Console.WriteLine("═══════════════════════════════════════════════════\n");

        await UpdateOperatorsExamplesAsync();
        await FindOneAndUpdateExamplesAsync();
        await BulkWriteExamplesAsync();
        await ProjectionExamplesAsync();
        await DistinctExamplesAsync();
        await ExistsAndTypeExamplesAsync();
        await ArrayQueryExamplesAsync();

        System.Console.WriteLine("\n✅ All advanced operations completed!");
    }

    #region UPDATE OPERATORS - Complete Coverage

    /// <summary>
    /// Demonstrates ALL update operators with SQL comparisons
    /// </summary>
    private async Task UpdateOperatorsExamplesAsync()
    {
        System.Console.WriteLine("══ UPDATE OPERATORS - COMPLETE REFERENCE ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $SET - Set field value
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ $set - Update field value");
        System.Console.WriteLine("   MongoDB: { $set: { name: 'New Name' } }");
        System.Console.WriteLine("   SQL:     UPDATE table SET name = 'New Name' WHERE ...\n");

        var customer = await _context.Customers.Find(_ => true).FirstOrDefaultAsync();
        if (customer != null)
        {
            var setUpdate = Builders<Customer>.Update.Set(c => c.Phone, "+91-11111-11111");
            await _context.Customers.UpdateOneAsync(
                Builders<Customer>.Filter.Eq(c => c.Id, customer.Id),
                setUpdate
            );
            System.Console.WriteLine($"   ✅ Updated phone for {customer.Name}\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // $UNSET - Remove field from document
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("2️⃣ $unset - Remove field from document");
        System.Console.WriteLine("   MongoDB: { $unset: { fieldName: '' } }");
        System.Console.WriteLine("   SQL:     ALTER TABLE DROP COLUMN (but MongoDB is per-document!)\n");

        // Unset removes a field completely from the document
        // In SQL, you can't remove a column per-row - MongoDB flexibility!
        var unsetUpdate = Builders<Customer>.Update.Unset("tempField");
        // Note: We're unsetting a field that may not exist - MongoDB handles gracefully
        System.Console.WriteLine("   ✅ $unset removes field entirely from document\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $INC - Increment/Decrement numeric value
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("3️⃣ $inc - Increment/Decrement value");
        System.Console.WriteLine("   MongoDB: { $inc: { stock: -1 } }");
        System.Console.WriteLine("   SQL:     UPDATE Products SET Stock = Stock - 1 WHERE ...\n");

        var product = await _context.Products.Find(_ => true).FirstOrDefaultAsync();
        if (product != null)
        {
            var incUpdate = Builders<Product>.Update.Inc(p => p.Stock, -1);
            await _context.Products.UpdateOneAsync(
                Builders<Product>.Filter.Eq(p => p.Id, product.Id),
                incUpdate
            );
            System.Console.WriteLine($"   ✅ Decremented stock for {product.Name}\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // $MUL - Multiply value
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("4️⃣ $mul - Multiply field value");
        System.Console.WriteLine("   MongoDB: { $mul: { price: 1.1 } }  // 10% increase");
        System.Console.WriteLine("   SQL:     UPDATE Products SET Price = Price * 1.1 WHERE ...\n");

        if (product != null)
        {
            var mulUpdate = Builders<Product>.Update.Mul(p => p.Price, 1.0m); // No change (x1)
            System.Console.WriteLine("   ✅ $mul multiplies numeric values (useful for discounts/markups)\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // $MIN - Update only if new value is less
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("5️⃣ $min - Update if new value is LESS than current");
        System.Console.WriteLine("   MongoDB: { $min: { lowestPrice: 100 } }");
        System.Console.WriteLine("   SQL:     UPDATE SET lowestPrice = LEAST(lowestPrice, 100)\n");

        // $min only updates if the new value is smaller
        var minUpdate = Builders<Product>.Update.Min(p => p.Price, 1m);
        System.Console.WriteLine("   ✅ $min is useful for tracking lowest values\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $MAX - Update only if new value is greater
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("6️⃣ $max - Update if new value is GREATER than current");
        System.Console.WriteLine("   MongoDB: { $max: { highScore: 500 } }");
        System.Console.WriteLine("   SQL:     UPDATE SET highScore = GREATEST(highScore, 500)\n");

        var maxUpdate = Builders<Product>.Update.Max(p => p.Stock, 1000);
        System.Console.WriteLine("   ✅ $max is useful for tracking highest values\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $RENAME - Rename field
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("7️⃣ $rename - Rename a field");
        System.Console.WriteLine("   MongoDB: { $rename: { oldName: 'newName' } }");
        System.Console.WriteLine("   SQL:     ALTER TABLE RENAME COLUMN (but per-document)\n");

        var renameUpdate = Builders<BsonDocument>.Update.Rename("oldField", "newField");
        System.Console.WriteLine("   ✅ $rename changes field name without changing value\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $PUSH - Add element to array
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("8️⃣ $push - Add element to array");
        System.Console.WriteLine("   MongoDB: { $push: { tags: 'newTag' } }");
        System.Console.WriteLine("   SQL:     INSERT INTO ProductTags (ProductId, Tag) VALUES (...)\n");

        if (product != null)
        {
            var pushUpdate = Builders<Product>.Update.Push(p => p.Tags, "demo-tag");
            await _context.Products.UpdateOneAsync(
                Builders<Product>.Filter.Eq(p => p.Id, product.Id),
                pushUpdate
            );
            System.Console.WriteLine($"   ✅ Added tag to {product.Name}\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // $ADDTOSET - Add to array (only if unique)
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("9️⃣ $addToSet - Add to array ONLY if not already present");
        System.Console.WriteLine("   MongoDB: { $addToSet: { tags: 'uniqueTag' } }");
        System.Console.WriteLine("   SQL:     INSERT WHERE NOT EXISTS (prevents duplicates)\n");

        if (product != null)
        {
            // $addToSet won't add if already exists - prevents duplicates!
            var addToSetUpdate = Builders<Product>.Update.AddToSet(p => p.Tags, "unique-tag");
            await _context.Products.UpdateOneAsync(
                Builders<Product>.Filter.Eq(p => p.Id, product.Id),
                addToSetUpdate
            );
            System.Console.WriteLine($"   ✅ AddToSet ensures no duplicate 'unique-tag'\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // $PULL - Remove element from array
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("🔟 $pull - Remove element from array");
        System.Console.WriteLine("   MongoDB: { $pull: { tags: 'tagToRemove' } }");
        System.Console.WriteLine("   SQL:     DELETE FROM ProductTags WHERE Tag = 'tagToRemove'\n");

        if (product != null)
        {
            var pullUpdate = Builders<Product>.Update.Pull(p => p.Tags, "demo-tag");
            await _context.Products.UpdateOneAsync(
                Builders<Product>.Filter.Eq(p => p.Id, product.Id),
                pullUpdate
            );
            System.Console.WriteLine($"   ✅ Removed 'demo-tag' from {product.Name}\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // $POP - Remove first or last array element
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣1️⃣ $pop - Remove first (-1) or last (1) array element");
        System.Console.WriteLine("   MongoDB: { $pop: { items: 1 } }  // Remove last");
        System.Console.WriteLine("   SQL:     No direct equivalent\n");

        var popUpdate = Builders<Product>.Update.PopLast(p => p.Tags);
        System.Console.WriteLine("   ✅ $pop removes from ends of array\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $CURRENTDATE - Set to current date/time
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣2️⃣ $currentDate - Set field to current timestamp");
        System.Console.WriteLine("   MongoDB: { $currentDate: { lastModified: true } }");
        System.Console.WriteLine("   SQL:     UPDATE SET LastModified = GETDATE()\n");

        var currentDateUpdate = Builders<Customer>.Update.CurrentDate(c => c.CreatedAt);
        System.Console.WriteLine("   ✅ $currentDate sets server-side timestamp\n");
    }

    #endregion

    #region FINDONEANDUPDATE - Atomic Operations

    /// <summary>
    /// FindOneAndUpdate - Find and modify in single atomic operation.
    /// 
    /// Why use this?
    /// - Atomic: No other operation can modify between find and update
    /// - Returns: Get the document before OR after update
    /// - Use cases: Counters, queues, inventory management
    /// 
    /// SQL Equivalent: 
    ///   UPDATE ... OUTPUT INSERTED.* ... (SQL Server)
    ///   UPDATE ... RETURNING * (PostgreSQL)
    /// </summary>
    private async Task FindOneAndUpdateExamplesAsync()
    {
        System.Console.WriteLine("\n══ FINDONEANDUPDATE - ATOMIC OPERATIONS ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Return ORIGINAL document (before update)
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ FindOneAndUpdate - Return BEFORE update");
        System.Console.WriteLine("   Use case: Get current value while incrementing (counters)\n");

        var product = await _context.Products.Find(p => p.Stock > 5).FirstOrDefaultAsync();
        if (product != null)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
            var update = Builders<Product>.Update.Inc(p => p.Stock, -1);

            // ReturnDocument.Before = get document BEFORE update
            var options = new FindOneAndUpdateOptions<Product>
            {
                ReturnDocument = ReturnDocument.Before
            };

            var beforeUpdate = await _context.Products.FindOneAndUpdateAsync(filter, update, options);
            System.Console.WriteLine($"   Stock BEFORE decrement: {beforeUpdate?.Stock}");
            System.Console.WriteLine($"   Stock AFTER decrement: {beforeUpdate?.Stock - 1}\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Return UPDATED document (after update)
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("2️⃣ FindOneAndUpdate - Return AFTER update");
        System.Console.WriteLine("   Use case: Update and immediately use new values\n");

        if (product != null)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
            var update = Builders<Product>.Update.Set(p => p.Stock, product.Stock); // Reset

            // ReturnDocument.After = get document AFTER update
            var options = new FindOneAndUpdateOptions<Product>
            {
                ReturnDocument = ReturnDocument.After
            };

            var afterUpdate = await _context.Products.FindOneAndUpdateAsync(filter, update, options);
            System.Console.WriteLine($"   Updated stock value: {afterUpdate?.Stock}\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // FindOneAndUpdate with UPSERT
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("3️⃣ FindOneAndUpdate with Upsert");
        System.Console.WriteLine("   MongoDB: { upsert: true }  // Insert if not found");
        System.Console.WriteLine("   SQL:     MERGE / INSERT ON CONFLICT UPDATE\n");

        // If document doesn't exist, create it!
        var upsertOptions = new FindOneAndUpdateOptions<BsonDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };
        System.Console.WriteLine("   ✅ Upsert = Update if exists, Insert if not\n");

        // ═══════════════════════════════════════════════════════════════════════
        // FindOneAndDelete
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("4️⃣ FindOneAndDelete - Atomic delete with return");
        System.Console.WriteLine("   Use case: Queue processing (get and remove atomically)\n");

        // Useful for queue patterns - atomically get next item and remove it
        System.Console.WriteLine("   ✅ FindOneAndDelete is perfect for queue patterns\n");

        // ═══════════════════════════════════════════════════════════════════════
        // FindOneAndReplace
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("5️⃣ FindOneAndReplace - Replace entire document atomically");
        System.Console.WriteLine("   Use case: Full document replacement with old value retrieval\n");
        System.Console.WriteLine("   ✅ FindOneAndReplace replaces entire document\n");
    }

    #endregion

    #region BULKWRITE - Batch Operations

    /// <summary>
    /// BulkWrite - Execute multiple write operations in a single call.
    /// 
    /// Benefits:
    /// - Single network round-trip
    /// - Can mix Insert, Update, Delete operations
    /// - Ordered or Unordered execution
    /// - Returns detailed results for each operation
    /// 
    /// SQL Equivalent: Batched statements or stored procedure with multiple operations
    /// </summary>
    private async Task BulkWriteExamplesAsync()
    {
        System.Console.WriteLine("\n══ BULKWRITE - BATCH OPERATIONS ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Mixed operations in single call
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ BulkWrite - Mixed Insert, Update, Delete in ONE call");
        System.Console.WriteLine("   Benefits: Single network round-trip, atomic-ish\n");

        var bulkOps = new List<WriteModel<Product>>
        {
            // INSERT - Add new product
            new InsertOneModel<Product>(new Product
            {
                Sku = $"BULK-{DateTime.Now.Ticks}",
                Name = "Bulk Insert Product",
                Category = "Bulk Test",
                Price = 999,
                Stock = 10
            }),

            // UPDATE - Modify existing
            new UpdateOneModel<Product>(
                Builders<Product>.Filter.Eq(p => p.Category, "Electronics"),
                Builders<Product>.Update.Inc(p => p.Stock, 1)
            ),

            // UPDATE MANY - Modify multiple documents
            new UpdateManyModel<Product>(
                Builders<Product>.Filter.Eq(p => p.Category, "Books"),
                Builders<Product>.Update.Set("inStock", true)
            ),

            // DELETE - Remove document
            new DeleteOneModel<Product>(
                Builders<Product>.Filter.Eq(p => p.Sku, "BULK-DELETE-ME")
            )
        };

        try
        {
            var result = await _context.Products.BulkWriteAsync(bulkOps);
            System.Console.WriteLine($"   Inserted: {result.InsertedCount}");
            System.Console.WriteLine($"   Modified: {result.ModifiedCount}");
            System.Console.WriteLine($"   Deleted:  {result.DeletedCount}\n");
        }
        catch (MongoBulkWriteException ex)
        {
            System.Console.WriteLine($"   ⚠️ Partial failure: {ex.WriteErrors.Count} errors\n");
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Ordered vs Unordered BulkWrite
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("2️⃣ Ordered vs Unordered Execution");
        System.Console.WriteLine("   Ordered (default):   Stop on first error");
        System.Console.WriteLine("   Unordered:           Continue on errors, report all\n");

        var unorderedOptions = new BulkWriteOptions { IsOrdered = false };
        System.Console.WriteLine("   ✅ Use Unordered for better performance when order doesn't matter\n");
    }

    #endregion

    #region PROJECTION - Select Fields

    /// <summary>
    /// Projection - Select only specific fields.
    /// 
    /// Benefits:
    /// - Less data transfer
    /// - Faster queries
    /// - Covered queries possible (index-only)
    /// 
    /// SQL Equivalent: SELECT col1, col2 FROM ... (instead of SELECT *)
    /// </summary>
    private async Task ProjectionExamplesAsync()
    {
        System.Console.WriteLine("\n══ PROJECTION - SELECT SPECIFIC FIELDS ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Include specific fields
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ Include only specific fields");
        System.Console.WriteLine("   MongoDB: find({}, { name: 1, email: 1 })");
        System.Console.WriteLine("   SQL:     SELECT name, email FROM Customers\n");

        var projection = Builders<Customer>.Projection
            .Include(c => c.Name)
            .Include(c => c.Email)
            .Exclude(c => c.Id);  // Exclude _id (included by default)

        var customersProjected = await _context.Customers
            .Find(_ => true)
            .Project(projection)
            .Limit(3)
            .ToListAsync();

        foreach (var doc in customersProjected)
        {
            System.Console.WriteLine($"   {doc}");
        }
        System.Console.WriteLine();

        // ═══════════════════════════════════════════════════════════════════════
        // Exclude specific fields
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("2️⃣ Exclude specific fields (return everything else)");
        System.Console.WriteLine("   MongoDB: find({}, { password: 0, ssn: 0 })");
        System.Console.WriteLine("   SQL:     No direct equivalent\n");

        var excludeProjection = Builders<Customer>.Projection
            .Exclude(c => c.Phone)
            .Exclude(c => c.Address);

        System.Console.WriteLine("   ✅ Exclusion is useful when you want most fields except a few\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Projection with expression
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("3️⃣ Projection to anonymous type (strongly typed)");

        var typedResults = await _context.Customers
            .Find(_ => true)
            .Project(c => new { c.Name, c.Email })
            .Limit(3)
            .ToListAsync();

        foreach (var item in typedResults)
        {
            System.Console.WriteLine($"   Name: {item.Name}, Email: {item.Email}");
        }
        System.Console.WriteLine();
    }

    #endregion

    #region DISTINCT - Unique Values

    /// <summary>
    /// Distinct - Get unique values for a field.
    /// 
    /// SQL Equivalent: SELECT DISTINCT column FROM table
    /// </summary>
    private async Task DistinctExamplesAsync()
    {
        System.Console.WriteLine("\n══ DISTINCT - UNIQUE VALUES ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Get distinct categories
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ Get all unique categories");
        System.Console.WriteLine("   MongoDB: db.products.distinct('category')");
        System.Console.WriteLine("   SQL:     SELECT DISTINCT category FROM Products\n");

        var categories = await _context.Products
            .DistinctAsync<string>("category", FilterDefinition<Product>.Empty);

        var categoryList = await categories.ToListAsync();
        System.Console.WriteLine($"   Categories: {string.Join(", ", categoryList)}\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Distinct with filter
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("2️⃣ Distinct with filter");
        System.Console.WriteLine("   MongoDB: db.customers.distinct('address.city', { isActive: true })");
        System.Console.WriteLine("   SQL:     SELECT DISTINCT city FROM ... WHERE IsActive = 1\n");

        var activeCities = await _context.Customers
            .DistinctAsync<string>(
                "address.city",
                Builders<Customer>.Filter.Eq(c => c.IsActive, true)
            );

        var cityList = await activeCities.ToListAsync();
        System.Console.WriteLine($"   Active customer cities: {string.Join(", ", cityList)}\n");
    }

    #endregion

    #region EXISTS AND TYPE - Field Existence Queries

    /// <summary>
    /// $exists and $type operators for schema-flexible queries.
    /// 
    /// MongoDB's flexible schema means documents can have different fields.
    /// These operators help query based on field existence and types.
    /// </summary>
    private async Task ExistsAndTypeExamplesAsync()
    {
        System.Console.WriteLine("\n══ EXISTS AND TYPE QUERIES ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $EXISTS - Check if field exists
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ $exists - Find documents where field exists");
        System.Console.WriteLine("   MongoDB: { phone: { $exists: true } }");
        System.Console.WriteLine("   SQL:     WHERE phone IS NOT NULL (but MongoDB checks existence)\n");

        var hasPhoneFilter = Builders<Customer>.Filter.Exists(c => c.Phone, true);
        var customersWithPhone = await _context.Customers.Find(hasPhoneFilter).CountDocumentsAsync();
        System.Console.WriteLine($"   Customers with phone: {customersWithPhone}\n");

        // Find documents where field does NOT exist
        System.Console.WriteLine("2️⃣ $exists: false - Find documents where field is MISSING");
        var noPhoneFilter = Builders<Customer>.Filter.Exists(c => c.Phone, false);
        System.Console.WriteLine("   ✅ Useful for migrating data or finding incomplete records\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $TYPE - Check field data type
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("3️⃣ $type - Find documents by field type");
        System.Console.WriteLine("   MongoDB: { price: { $type: 'decimal' } }");
        System.Console.WriteLine("   SQL:     No equivalent (SQL is strictly typed)\n");

        // MongoDB BSON types: string, int, double, decimal, objectId, bool, date, array, etc.
        var typeFilter = Builders<BsonDocument>.Filter.Type("price", BsonType.Decimal128);
        System.Console.WriteLine("   ✅ Useful for finding documents with unexpected field types\n");
    }

    #endregion

    #region ARRAY QUERY OPERATORS

    /// <summary>
    /// Array Query Operators - Query documents based on array contents.
    /// 
    /// MongoDB excels at querying arrays - a major advantage over SQL!
    /// </summary>
    private async Task ArrayQueryExamplesAsync()
    {
        System.Console.WriteLine("\n══ ARRAY QUERY OPERATORS ══\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Simple array match
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("1️⃣ Simple array element match");
        System.Console.WriteLine("   MongoDB: { tags: 'electronics' }  // Match if array contains");
        System.Console.WriteLine("   SQL:     Would require JOIN with Tags table\n");

        var tagFilter = Builders<Product>.Filter.AnyEq(p => p.Tags, "laptop");
        var productsWithTag = await _context.Products.Find(tagFilter).ToListAsync();
        System.Console.WriteLine($"   Products with 'laptop' tag: {productsWithTag.Count}\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $ALL - Must contain ALL specified elements
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("2️⃣ $all - Array must contain ALL specified values");
        System.Console.WriteLine("   MongoDB: { tags: { $all: ['laptop', 'computer'] } }");
        System.Console.WriteLine("   SQL:     Complex subquery with COUNT\n");

        var allFilter = Builders<Product>.Filter.All(p => p.Tags, new[] { "laptop", "computer" });
        var productsWithAllTags = await _context.Products.Find(allFilter).CountDocumentsAsync();
        System.Console.WriteLine($"   Products with BOTH 'laptop' AND 'computer': {productsWithAllTags}\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $SIZE - Array has exact size
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("3️⃣ $size - Array has exact number of elements");
        System.Console.WriteLine("   MongoDB: { tags: { $size: 3 } }");
        System.Console.WriteLine("   SQL:     Would require COUNT in subquery\n");

        var sizeFilter = Builders<Product>.Filter.Size(p => p.Tags, 3);
        var productsWithThreeTags = await _context.Products.Find(sizeFilter).CountDocumentsAsync();
        System.Console.WriteLine($"   Products with exactly 3 tags: {productsWithThreeTags}\n");

        // ═══════════════════════════════════════════════════════════════════════
        // $ELEMMATCH - Match array element with multiple conditions
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("4️⃣ $elemMatch - Match element with multiple conditions");
        System.Console.WriteLine("   MongoDB: { items: { $elemMatch: { qty: { $gt: 5 }, price: { $lt: 100 } } } }");
        System.Console.WriteLine("   SQL:     Complex JOIN with multiple conditions\n");

        var elemMatchFilter = Builders<Order>.Filter.ElemMatch(
            o => o.Items,
            Builders<OrderItem>.Filter.And(
                Builders<OrderItem>.Filter.Gt(i => i.Quantity, 1),
                Builders<OrderItem>.Filter.Lt(i => i.Price, 10000)
            )
        );
        var matchingOrders = await _context.Orders.Find(elemMatchFilter).CountDocumentsAsync();
        System.Console.WriteLine($"   Orders with items: qty > 1 AND price < 10000: {matchingOrders}\n");

        // ═══════════════════════════════════════════════════════════════════════
        // Array index access
        // ═══════════════════════════════════════════════════════════════════════
        System.Console.WriteLine("5️⃣ Array index access");
        System.Console.WriteLine("   MongoDB: { 'tags.0': 'first-tag' }  // First element");
        System.Console.WriteLine("   SQL:     No concept of ordered array elements\n");

        var firstTagFilter = Builders<BsonDocument>.Filter.Eq("tags.0", "electronics");
        System.Console.WriteLine("   ✅ Can query specific array positions!\n");
    }

    #endregion
}

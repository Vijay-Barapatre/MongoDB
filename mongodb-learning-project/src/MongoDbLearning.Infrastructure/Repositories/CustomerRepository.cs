using MongoDB.Driver;
using MongoDbLearning.Core.Entities;

namespace MongoDbLearning.Infrastructure.Repositories;

/// <summary>
/// Customer Repository - Demonstrates CRUD Operations
/// 
/// This repository shows MongoDB CRUD operations with their SQL equivalents.
/// Each method includes detailed comments explaining the MongoDB concepts.
/// 
/// Key Learning Points:
/// 1. Filter builders for type-safe queries
/// 2. Update builders for partial updates
/// 3. Async operations (MongoDB driver is async-first)
/// </summary>
public class CustomerRepository
{
    private readonly IMongoCollection<Customer> _customers;

    public CustomerRepository(IMongoCollection<Customer> customers)
    {
        _customers = customers;
    }

    #region CREATE Operations

    /// <summary>
    /// Insert a single customer.
    /// 
    /// MongoDB: db.customers.insertOne(document)
    /// SQL: INSERT INTO Customers (...) VALUES (...)
    /// 
    /// The _id is auto-generated if not provided.
    /// </summary>
    public async Task<Customer> CreateAsync(Customer customer)
    {
        customer.CreatedAt = DateTime.UtcNow;
        await _customers.InsertOneAsync(customer);
        return customer;
    }

    /// <summary>
    /// Insert multiple customers at once.
    /// 
    /// MongoDB: db.customers.insertMany([doc1, doc2, ...])
    /// SQL: INSERT INTO Customers (...) VALUES (...), (...), (...)
    /// 
    /// Benefits:
    /// - Single network round-trip
    /// - Atomic (all succeed or all fail)
    /// - More efficient than multiple insertOne calls
    /// </summary>
    public async Task CreateManyAsync(IEnumerable<Customer> customers)
    {
        var customerList = customers.ToList();
        foreach (var customer in customerList)
        {
            customer.CreatedAt = DateTime.UtcNow;
        }
        await _customers.InsertManyAsync(customerList);
    }

    #endregion

    #region READ Operations

    /// <summary>
    /// Get customer by ID.
    /// 
    /// MongoDB: db.customers.findOne({ _id: ObjectId("...") })
    /// SQL: SELECT * FROM Customers WHERE Id = @id
    /// 
    /// Uses filter builder for type-safe query construction.
    /// </summary>
    public async Task<Customer?> GetByIdAsync(string id)
    {
        // FilterDefinitionBuilder creates type-safe filters
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, id);
        return await _customers.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Get customer by email.
    /// 
    /// MongoDB: db.customers.findOne({ email: "..." })
    /// SQL: SELECT * FROM Customers WHERE Email = @email
    /// 
    /// Consider adding unique index on email field!
    /// </summary>
    public async Task<Customer?> GetByEmailAsync(string email)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Email, email);
        return await _customers.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Get all active customers.
    /// 
    /// MongoDB: db.customers.find({ isActive: true })
    /// SQL: SELECT * FROM Customers WHERE IsActive = 1
    /// 
    /// Soft delete pattern: Always filter by isActive for regular queries.
    /// </summary>
    public async Task<List<Customer>> GetAllActiveAsync()
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.IsActive, true);
        return await _customers.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Get customers by city.
    /// 
    /// MongoDB: db.customers.find({ "address.city": "Mumbai" })
    /// SQL: SELECT * FROM Customers c JOIN Addresses a ON c.Id = a.CustomerId WHERE a.City = 'Mumbai'
    /// 
    /// Notice: MongoDB can query nested fields directly with dot notation!
    /// No JOIN needed because address is embedded.
    /// </summary>
    public async Task<List<Customer>> GetByCityAsync(string city)
    {
        // Querying embedded document field
        var filter = Builders<Customer>.Filter.Eq("address.city", city);
        return await _customers.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Search customers by name (case-insensitive, partial match).
    /// 
    /// MongoDB: db.customers.find({ name: { $regex: /pattern/i } })
    /// SQL: SELECT * FROM Customers WHERE Name LIKE '%pattern%'
    /// 
    /// Uses regex for flexible text matching.
    /// For production, consider text indexes for better performance.
    /// </summary>
    public async Task<List<Customer>> SearchByNameAsync(string searchTerm)
    {
        // Case-insensitive regex search
        var filter = Builders<Customer>.Filter.Regex(
            c => c.Name, 
            new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")
        );
        return await _customers.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Get customers with pagination.
    /// 
    /// MongoDB: db.customers.find().skip(offset).limit(pageSize)
    /// SQL: SELECT * FROM Customers ORDER BY Name OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY
    /// 
    /// Offset-based Pagination:
    /// - Simple to implement
    /// - Good for small datasets
    /// - Performance degrades with large offsets (must scan skipped docs)
    /// 
    /// For large datasets, use cursor-based pagination (see next method).
    /// </summary>
    public async Task<List<Customer>> GetPagedAsync(int page, int pageSize)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.IsActive, true);
        
        return await _customers
            .Find(filter)
            .SortBy(c => c.Name)        // Always sort for consistent pagination
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    /// <summary>
    /// Cursor-based pagination (more efficient for large datasets).
    /// 
    /// MongoDB: db.customers.find({ _id: { $gt: lastId } }).limit(pageSize)
    /// 
    /// Benefits:
    /// - Consistent performance regardless of page number
    /// - No duplicate/missing records when data changes
    /// - Works well with real-time data
    /// 
    /// Drawback:
    /// - Can't jump to arbitrary page
    /// </summary>
    public async Task<List<Customer>> GetNextPageAsync(string? lastId, int pageSize)
    {
        FilterDefinition<Customer> filter;
        
        if (string.IsNullOrEmpty(lastId))
        {
            // First page
            filter = Builders<Customer>.Filter.Eq(c => c.IsActive, true);
        }
        else
        {
            // Subsequent pages - get records after lastId
            filter = Builders<Customer>.Filter.And(
                Builders<Customer>.Filter.Eq(c => c.IsActive, true),
                Builders<Customer>.Filter.Gt(c => c.Id, lastId)
            );
        }

        return await _customers
            .Find(filter)
            .SortBy(c => c.Id)
            .Limit(pageSize)
            .ToListAsync();
    }

    /// <summary>
    /// Count total active customers.
    /// 
    /// MongoDB: db.customers.countDocuments({ isActive: true })
    /// SQL: SELECT COUNT(*) FROM Customers WHERE IsActive = 1
    /// </summary>
    public async Task<long> CountActiveAsync()
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.IsActive, true);
        return await _customers.CountDocumentsAsync(filter);
    }

    #endregion

    #region UPDATE Operations

    /// <summary>
    /// Update entire customer document (replace).
    /// 
    /// MongoDB: db.customers.replaceOne({ _id: id }, newDocument)
    /// SQL: UPDATE Customers SET Col1=@val1, Col2=@val2, ... WHERE Id = @id
    /// 
    /// Warning: This replaces the ENTIRE document!
    /// Any fields not in the new document are removed.
    /// </summary>
    public async Task<bool> ReplaceAsync(Customer customer)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, customer.Id);
        var result = await _customers.ReplaceOneAsync(filter, customer);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Partial update - change only specific fields.
    /// 
    /// MongoDB: db.customers.updateOne({ _id: id }, { $set: { name: "New Name" } })
    /// SQL: UPDATE Customers SET Name = 'New Name' WHERE Id = @id
    /// 
    /// This is more efficient than replace when updating few fields.
    /// Only specified fields are modified; others remain unchanged.
    /// </summary>
    public async Task<bool> UpdateNameAsync(string id, string newName)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, id);
        
        // UpdateDefinitionBuilder creates update operations
        var update = Builders<Customer>.Update
            .Set(c => c.Name, newName);
        
        var result = await _customers.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Update multiple fields at once.
    /// 
    /// MongoDB: db.customers.updateOne({ _id: id }, { $set: { field1: val1, field2: val2 } })
    /// 
    /// Combine multiple Set operations for efficient updates.
    /// </summary>
    public async Task<bool> UpdateContactInfoAsync(string id, string? email, string? phone)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, id);
        
        // Chain multiple updates
        var updateBuilder = Builders<Customer>.Update;
        var updates = new List<UpdateDefinition<Customer>>();
        
        if (email != null)
            updates.Add(updateBuilder.Set(c => c.Email, email));
        if (phone != null)
            updates.Add(updateBuilder.Set(c => c.Phone, phone));
        
        if (updates.Count == 0) return false;
        
        var combinedUpdate = updateBuilder.Combine(updates);
        var result = await _customers.UpdateOneAsync(filter, combinedUpdate);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Update embedded address.
    /// 
    /// MongoDB: db.customers.updateOne({ _id: id }, { $set: { address: {...} } })
    /// 
    /// Updates the entire embedded document at once.
    /// </summary>
    public async Task<bool> UpdateAddressAsync(string id, Address newAddress)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, id);
        var update = Builders<Customer>.Update.Set(c => c.Address, newAddress);
        
        var result = await _customers.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Update many customers matching a condition.
    /// 
    /// MongoDB: db.customers.updateMany({ city: "Mumbai" }, { $set: { state: "Maharashtra" } })
    /// SQL: UPDATE Customers SET State = 'Maharashtra' WHERE City = 'Mumbai'
    /// </summary>
    public async Task<long> UpdateManyAsync(string city, string state)
    {
        var filter = Builders<Customer>.Filter.Eq("address.city", city);
        var update = Builders<Customer>.Update.Set("address.state", state);
        
        var result = await _customers.UpdateManyAsync(filter, update);
        return result.ModifiedCount;
    }

    #endregion

    #region DELETE Operations

    /// <summary>
    /// Soft delete - mark as inactive (recommended approach).
    /// 
    /// MongoDB: db.customers.updateOne({ _id: id }, { $set: { isActive: false } })
    /// SQL: UPDATE Customers SET IsActive = 0 WHERE Id = @id
    /// 
    /// Benefits of soft delete:
    /// - Data can be recovered
    /// - Audit trail maintained
    /// - Foreign key relationships preserved
    /// - Historical data available for analytics
    /// </summary>
    public async Task<bool> SoftDeleteAsync(string id)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, id);
        var update = Builders<Customer>.Update.Set(c => c.IsActive, false);
        
        var result = await _customers.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Hard delete - permanently remove document.
    /// 
    /// MongoDB: db.customers.deleteOne({ _id: id })
    /// SQL: DELETE FROM Customers WHERE Id = @id
    /// 
    /// Warning: This permanently removes the document!
    /// Consider soft delete for production systems.
    /// </summary>
    public async Task<bool> HardDeleteAsync(string id)
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.Id, id);
        var result = await _customers.DeleteOneAsync(filter);
        return result.DeletedCount > 0;
    }

    /// <summary>
    /// Delete many - remove multiple documents.
    /// 
    /// MongoDB: db.customers.deleteMany({ isActive: false, createdAt: { $lt: date } })
    /// SQL: DELETE FROM Customers WHERE IsActive = 0 AND CreatedAt < @date
    /// 
    /// Use case: Cleanup old inactive records.
    /// </summary>
    public async Task<long> DeleteInactiveOlderThanAsync(DateTime cutoffDate)
    {
        var filter = Builders<Customer>.Filter.And(
            Builders<Customer>.Filter.Eq(c => c.IsActive, false),
            Builders<Customer>.Filter.Lt(c => c.CreatedAt, cutoffDate)
        );
        
        var result = await _customers.DeleteManyAsync(filter);
        return result.DeletedCount;
    }

    #endregion
}

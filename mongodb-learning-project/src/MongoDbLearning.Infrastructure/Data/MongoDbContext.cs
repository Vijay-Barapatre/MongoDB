using MongoDB.Driver;
using MongoDbLearning.Core.Entities;

namespace MongoDbLearning.Infrastructure.Data;

/// <summary>
/// MongoDB Database Context
/// 
/// This class manages the MongoDB connection and provides access to collections.
/// 
/// Key Concepts:
/// 1. MongoClient - Represents a connection to MongoDB server (connection pool)
/// 2. IMongoDatabase - Represents a specific database
/// 3. IMongoCollection<T> - Represents a collection (like a table in SQL)
/// 
/// Design Pattern: Repository's entry point
/// Similar to Entity Framework's DbContext
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly MongoClient _client;

    /// <summary>
    /// Connection string to MongoDB.
    /// 
    /// Format: mongodb://[username:password@]host[:port]/[database]
    /// 
    /// Examples:
    /// - Local: mongodb://localhost:27017
    /// - With auth: mongodb://user:pass@localhost:27017
    /// </summary>
    public const string DefaultConnectionString = "mongodb://localhost:27017";
    
    /// <summary>
    /// Database name for the Order Management System.
    /// </summary>
    public const string DatabaseName = "OrderManagementDB";

    /// <summary>
    /// Initializes MongoDB context with connection string.
    /// 
    /// MongoDB Driver automatically handles:
    /// - Connection pooling (default: 100 connections)
    /// - Reconnection on failure
    /// - Load balancing (for replica sets)
    /// </summary>
    /// <param name="connectionString">MongoDB connection string</param>
    public MongoDbContext(string connectionString = DefaultConnectionString)
    {
        // Create MongoDB client settings
        var settings = MongoClientSettings.FromConnectionString(connectionString);
        
        // Optional: Configure connection pool
        settings.MaxConnectionPoolSize = 50;
        settings.MinConnectionPoolSize = 5;
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        
        // Create the client (manages connection pool)
        _client = new MongoClient(settings);
        
        // Get reference to our database
        _database = _client.GetDatabase(DatabaseName);
    }

    /// <summary>
    /// Gets the MongoClient for advanced operations (e.g., transactions).
    /// </summary>
    public MongoClient Client => _client;

    /// <summary>
    /// Gets the database instance for direct operations.
    /// </summary>
    public IMongoDatabase Database => _database;

    #region Collection Properties
    
    /// <summary>
    /// Customers collection.
    /// 
    /// IMongoCollection<Customer> provides typed access to documents.
    /// The driver automatically serializes/deserializes between C# objects and BSON.
    /// 
    /// SQL Equivalent: SELECT * FROM Customers
    /// </summary>
    public IMongoCollection<Customer> Customers 
        => _database.GetCollection<Customer>("customers");

    /// <summary>
    /// Products collection.
    /// </summary>
    public IMongoCollection<Product> Products 
        => _database.GetCollection<Product>("products");

    /// <summary>
    /// Orders collection.
    /// </summary>
    public IMongoCollection<Order> Orders 
        => _database.GetCollection<Order>("orders");

    /// <summary>
    /// Audit logs collection with TTL index.
    /// </summary>
    public IMongoCollection<AuditLog> AuditLogs 
        => _database.GetCollection<AuditLog>("audit_logs");

    #endregion

    #region Database Operations

    /// <summary>
    /// Tests the connection to MongoDB.
    /// 
    /// Useful for health checks and startup validation.
    /// </summary>
    /// <returns>True if connection is successful</returns>
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            // Ping the database
            await _database.RunCommandAsync<dynamic>(new MongoDB.Bson.BsonDocument("ping", 1));
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Lists all collections in the database.
    /// 
    /// mongosh equivalent: show collections
    /// </summary>
    public async Task<List<string>> GetCollectionNamesAsync()
    {
        var collections = await _database.ListCollectionNamesAsync();
        return await collections.ToListAsync();
    }

    /// <summary>
    /// Drops all collections (for testing/reset).
    /// 
    /// WARNING: This deletes all data!
    /// 
    /// mongosh equivalent: 
    /// db.customers.drop()
    /// db.orders.drop()
    /// etc.
    /// </summary>
    public async Task DropAllCollectionsAsync()
    {
        await _database.DropCollectionAsync("customers");
        await _database.DropCollectionAsync("products");
        await _database.DropCollectionAsync("orders");
        await _database.DropCollectionAsync("audit_logs");
    }

    /// <summary>
    /// Gets database statistics.
    /// 
    /// mongosh equivalent: db.stats()
    /// </summary>
    public async Task<MongoDB.Bson.BsonDocument> GetDatabaseStatsAsync()
    {
        var command = new MongoDB.Bson.BsonDocument("dbStats", 1);
        return await _database.RunCommandAsync<MongoDB.Bson.BsonDocument>(command);
    }

    #endregion
}

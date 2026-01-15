using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbLearning.Core.Entities;

/// <summary>
/// Product entity representing items available for sale.
/// 
/// MongoDB Concept: Root document in 'products' collection.
/// 
/// Key Learning Points:
/// 1. Products are referenced by Orders (not embedded)
/// 2. Stock management requires careful update handling
/// 3. Consider indexing on 'sku' and 'category'
/// </summary>
public class Product
{
    /// <summary>
    /// Unique identifier for the product.
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Stock Keeping Unit - unique business identifier.
    /// 
    /// This should have a unique index for fast lookups.
    /// Unlike _id, SKU is business-meaningful.
    /// 
    /// SQL Equivalent: UNIQUE constraint on SKU column
    /// </summary>
    [BsonElement("sku")]
    public required string Sku { get; set; }

    /// <summary>
    /// Product name.
    /// 
    /// Consider text index for full-text search capability.
    /// </summary>
    [BsonElement("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Product description.
    /// </summary>
    [BsonElement("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Product category for filtering/grouping.
    /// 
    /// Index this field if you frequently filter by category.
    /// </summary>
    [BsonElement("category")]
    public required string Category { get; set; }

    /// <summary>
    /// Product price in INR.
    /// 
    /// [BsonRepresentation(BsonType.Decimal128)] ensures precise decimal handling
    /// Important for financial calculations!
    /// </summary>
    [BsonElement("price")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Price { get; set; }

    /// <summary>
    /// Current stock quantity.
    /// 
    /// Warning: Updating stock requires careful concurrency handling.
    /// Consider using transactions or atomic operations.
    /// </summary>
    [BsonElement("stock")]
    public int Stock { get; set; }

    /// <summary>
    /// Product tags for enhanced searchability.
    /// 
    /// MongoDB Pattern: Arrays can be indexed for multi-key queries.
    /// Query: { tags: "electronics" } finds all products with that tag.
    /// </summary>
    [BsonElement("tags")]
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Date when product was added.
    /// </summary>
    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    [BsonElement("updatedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete / active flag.
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
}

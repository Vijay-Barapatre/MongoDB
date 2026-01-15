using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbLearning.Core.Entities;

/// <summary>
/// Customer entity representing a customer in the Order Management System.
/// 
/// MongoDB Concept: This is a "root document" - it's stored as a top-level document
/// in the 'customers' collection.
/// 
/// SQL Equivalent: Think of this as a row in the 'Customers' table
/// 
/// Key Learning Points:
/// 1. [BsonId] marks this as the primary key (_id in MongoDB)
/// 2. ObjectId is MongoDB's unique identifier type (12 bytes)
/// 3. BsonRepresentation allows ObjectId to be represented as string in some contexts
/// </summary>
public class Customer
{
    /// <summary>
    /// Unique identifier for the customer.
    /// 
    /// MongoDB auto-generates this if not provided during insert.
    /// Format: 12-byte value = 4-byte timestamp + 5-byte random + 3-byte counter
    /// 
    /// SQL Equivalent: INT IDENTITY or GUID PRIMARY KEY
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Customer's full name.
    /// 
    /// [BsonElement] specifies the field name in MongoDB (lowercase convention)
    /// </summary>
    [BsonElement("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Customer's email address (should be unique).
    /// 
    /// Consider adding a unique index on this field for fast lookups.
    /// </summary>
    [BsonElement("email")]
    public required string Email { get; set; }

    /// <summary>
    /// Customer's phone number.
    /// </summary>
    [BsonElement("phone")]
    public string? Phone { get; set; }

    /// <summary>
    /// Embedded address object.
    /// 
    /// MongoDB Concept: EMBEDDING - Address is stored inside the Customer document
    /// This is efficient because address is always accessed with customer.
    /// 
    /// SQL Equivalent: Would require a separate 'Addresses' table with a foreign key
    /// </summary>
    [BsonElement("address")]
    public Address? Address { get; set; }

    /// <summary>
    /// When the customer was created.
    /// 
    /// [BsonDateTimeOptions] ensures UTC timezone handling
    /// </summary>
    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete flag - allows "deleting" without actually removing data.
    /// 
    /// Real-world pattern: Instead of DELETE, update isActive = false
    /// All queries should include { isActive: true } filter
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Schema version for handling migrations.
    /// 
    /// MongoDB Pattern: Since schema is flexible, track version to handle
    /// documents created with different structures.
    /// </summary>
    [BsonElement("schemaVersion")]
    public int SchemaVersion { get; set; } = 1;
}

/// <summary>
/// Embedded address document.
/// 
/// This is NOT a separate collection - it's embedded inside Customer.
/// 
/// When to Embed:
/// - Data is always accessed together
/// - One-to-one relationship
/// - Data doesn't need to be queried independently
/// </summary>
public class Address
{
    [BsonElement("street")]
    public string? Street { get; set; }

    [BsonElement("city")]
    public string? City { get; set; }

    [BsonElement("state")]
    public string? State { get; set; }

    [BsonElement("pincode")]
    public string? Pincode { get; set; }

    [BsonElement("country")]
    public string Country { get; set; } = "India";
}

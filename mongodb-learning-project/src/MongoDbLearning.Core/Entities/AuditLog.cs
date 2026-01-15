using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbLearning.Core.Entities;

/// <summary>
/// Audit log entry for tracking system events.
/// 
/// MongoDB Pattern: TTL (Time-To-Live) Index
/// - Audit logs can use TTL index to auto-expire old documents
/// - Set expiresAt field, MongoDB automatically deletes expired docs
/// - Saves storage, no manual cleanup needed
/// 
/// Use Case: Keep audit logs for 30 days, then auto-delete
/// 
/// SQL Equivalent: Would need a scheduled job to delete old records
/// </summary>
public class AuditLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Type of action performed.
    /// </summary>
    [BsonElement("action")]
    [BsonRepresentation(BsonType.String)]
    public AuditAction Action { get; set; }

    /// <summary>
    /// Which collection was affected.
    /// </summary>
    [BsonElement("collection")]
    public required string Collection { get; set; }

    /// <summary>
    /// ID of the document that was modified.
    /// </summary>
    [BsonElement("documentId")]
    public string? DocumentId { get; set; }

    /// <summary>
    /// User or system that made the change.
    /// </summary>
    [BsonElement("performedBy")]
    public required string PerformedBy { get; set; }

    /// <summary>
    /// Additional details about the action.
    /// 
    /// BsonDocument allows storing any shape of data.
    /// Flexible schema - each audit log can have different details.
    /// </summary>
    [BsonElement("details")]
    public BsonDocument? Details { get; set; }

    /// <summary>
    /// When the action occurred.
    /// </summary>
    [BsonElement("timestamp")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When this document should expire.
    /// 
    /// TTL Index: Create an index on this field with expireAfterSeconds: 0
    /// MongoDB will delete the document when current time > expiresAt
    /// 
    /// Example index creation:
    /// db.audit_logs.createIndex({ "expiresAt": 1 }, { expireAfterSeconds: 0 })
    /// </summary>
    [BsonElement("expiresAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(30);
}

/// <summary>
/// Types of audit actions.
/// </summary>
public enum AuditAction
{
    Create,
    Read,
    Update,
    Delete,
    Login,
    Logout,
    StatusChange
}

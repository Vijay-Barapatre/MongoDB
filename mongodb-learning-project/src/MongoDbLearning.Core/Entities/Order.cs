using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbLearning.Core.Entities;

/// <summary>
/// Order entity - demonstrates KEY MongoDB patterns:
/// 1. EMBEDDING: OrderItems are embedded inside Order
/// 2. REFERENCING: CustomerId references a Customer document
/// 
/// Why Embed OrderItems?
/// - Order items are ONLY accessed with their parent order
/// - No need to query items independently
/// - Atomic updates (entire order updated at once)
/// - Better read performance (single document read)
/// 
/// Why Reference Customer?
/// - Customer exists independently of orders
/// - Customer data changes (update in one place)
/// - Avoid data duplication
/// - Customer may have many orders (embedding would bloat)
/// </summary>
public class Order
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Business-friendly order number.
    /// 
    /// Format: ORD-YYYYMMDD-XXXX
    /// Should be unique - add unique index.
    /// </summary>
    [BsonElement("orderNumber")]
    public required string OrderNumber { get; set; }

    /// <summary>
    /// Reference to the Customer document.
    /// 
    /// MongoDB Pattern: REFERENCING
    /// - Stores the _id of related document
    /// - Use $lookup aggregation to join data when needed
    /// - Similar to foreign key in SQL
    /// 
    /// SQL Equivalent: CustomerId INT FOREIGN KEY REFERENCES Customers(Id)
    /// </summary>
    [BsonElement("customerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string CustomerId { get; set; }

    /// <summary>
    /// Denormalized customer name for display purposes.
    /// 
    /// MongoDB Pattern: DENORMALIZATION
    /// - Duplicate customer name here for easy display
    /// - Avoids $lookup for simple order listings
    /// - Trade-off: must update if customer name changes
    /// 
    /// This is common in MongoDB - intentional data duplication for read performance.
    /// </summary>
    [BsonElement("customerName")]
    public string? CustomerName { get; set; }

    /// <summary>
    /// Embedded array of order items.
    /// 
    /// MongoDB Pattern: EMBEDDING (One-to-Many)
    /// - Items stored directly in the order document
    /// - Maximum document size: 16MB (should never hit this for orders)
    /// - All items loaded when order is queried
    /// 
    /// SQL Equivalent: Would require OrderItems table with OrderId foreign key
    /// </summary>
    [BsonElement("items")]
    public List<OrderItem> Items { get; set; } = new();

    /// <summary>
    /// Calculated total amount.
    /// 
    /// Consider: Calculate on the fly vs store denormalized?
    /// We store it for:
    /// - Quick aggregations (sum of all orders)
    /// - Historical accuracy (price may change)
    /// </summary>
    [BsonElement("totalAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Order status using enum.
    /// 
    /// [BsonRepresentation(BsonType.String)] stores as string in MongoDB
    /// Makes documents human-readable: "Confirmed" instead of 1
    /// </summary>
    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>
    /// Shipping address - embedded object.
    /// 
    /// Copied from customer at order time (historical accuracy).
    /// </summary>
    [BsonElement("shippingAddress")]
    public Address? ShippingAddress { get; set; }

    /// <summary>
    /// Optional notes.
    /// </summary>
    [BsonElement("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// Order creation timestamp.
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
    /// When order was shipped.
    /// 
    /// Nullable because not all orders are shipped yet.
    /// </summary>
    [BsonElement("shippedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? ShippedAt { get; set; }

    /// <summary>
    /// When order was delivered.
    /// </summary>
    [BsonElement("deliveredAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonIgnoreIfNull]
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Soft delete flag.
    /// </summary>
    [BsonElement("isDeleted")]
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Schema version for migrations.
    /// </summary>
    [BsonElement("schemaVersion")]
    public int SchemaVersion { get; set; } = 1;
}

/// <summary>
/// Embedded order item.
/// 
/// This is NOT a separate collection!
/// Items live inside their parent Order document.
/// 
/// Benefits:
/// - Single read gets entire order with all items
/// - Atomic updates (add/remove items in one operation)
/// - No joins needed
/// 
/// Trade-offs:
/// - Can't query items across all orders efficiently
/// - Order document grows with more items
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Reference to the Product.
    /// 
    /// We store productId to link back if needed,
    /// but also denormalize name/price at order time.
    /// </summary>
    [BsonElement("productId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string ProductId { get; set; }

    /// <summary>
    /// Denormalized product SKU.
    /// </summary>
    [BsonElement("sku")]
    public required string Sku { get; set; }

    /// <summary>
    /// Denormalized product name at time of order.
    /// 
    /// Historical accuracy: Product name might change later,
    /// but order should reflect what customer ordered.
    /// </summary>
    [BsonElement("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Quantity ordered.
    /// </summary>
    [BsonElement("quantity")]
    public int Quantity { get; set; }

    /// <summary>
    /// Price at time of order.
    /// 
    /// Critical: Store price when order was placed!
    /// Product prices change, but order price is fixed.
    /// </summary>
    [BsonElement("price")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Price { get; set; }

    /// <summary>
    /// Calculated subtotal for this line item.
    /// </summary>
    [BsonElement("subtotal")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Subtotal { get; set; }
}

/// <summary>
/// Order status enumeration.
/// 
/// Stored as string in MongoDB for readability.
/// </summary>
public enum OrderStatus
{
    Pending,
    Confirmed,
    Processing,
    Shipped,
    Delivered,
    Cancelled,
    Refunded
}

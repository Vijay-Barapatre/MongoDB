using MongoDB.Bson;
using MongoDB.Driver;
using MongoDbLearning.Core.Entities;

namespace MongoDbLearning.Infrastructure.Repositories;

/// <summary>
/// Order Repository - Demonstrates:
/// 1. Working with embedded documents (OrderItems)
/// 2. Reference handling (CustomerId)
/// 3. Aggregation pipelines
/// 4. Array operations ($push, $pull)
/// </summary>
public class OrderRepository
{
    private readonly IMongoCollection<Order> _orders;

    public OrderRepository(IMongoCollection<Order> orders)
    {
        _orders = orders;
    }

    #region CREATE Operations

    /// <summary>
    /// Create new order with embedded items.
    /// 
    /// MongoDB: db.orders.insertOne({ ... })
    /// 
    /// Notice: Items array is embedded directly in the order document.
    /// No need for a separate OrderItems table/collection!
    /// </summary>
    public async Task<Order> CreateAsync(Order order)
    {
        order.CreatedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        
        // Calculate total from items
        order.TotalAmount = order.Items.Sum(item => item.Subtotal);
        
        await _orders.InsertOneAsync(order);
        return order;
    }

    #endregion

    #region READ Operations

    /// <summary>
    /// Get order by ID.
    /// </summary>
    public async Task<Order?> GetByIdAsync(string id)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Id, id);
        return await _orders.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Get order by order number.
    /// </summary>
    public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.OrderNumber, orderNumber);
        return await _orders.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Get all orders for a customer.
    /// 
    /// MongoDB: db.orders.find({ customerId: ObjectId("...") })
    /// SQL: SELECT * FROM Orders WHERE CustomerId = @customerId
    /// </summary>
    public async Task<List<Order>> GetByCustomerIdAsync(string customerId)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.CustomerId, customerId);
        return await _orders
            .Find(filter)
            .SortByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get orders by status.
    /// 
    /// MongoDB: db.orders.find({ status: "Pending" })
    /// SQL: SELECT * FROM Orders WHERE Status = 'Pending'
    /// </summary>
    public async Task<List<Order>> GetByStatusAsync(OrderStatus status)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Status, status);
        return await _orders.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Get orders with total amount above threshold.
    /// 
    /// MongoDB: db.orders.find({ totalAmount: { $gte: 10000 } })
    /// SQL: SELECT * FROM Orders WHERE TotalAmount >= 10000
    /// </summary>
    public async Task<List<Order>> GetOrdersAboveAmountAsync(decimal minAmount)
    {
        var filter = Builders<Order>.Filter.Gte(o => o.TotalAmount, minAmount);
        return await _orders
            .Find(filter)
            .SortByDescending(o => o.TotalAmount)
            .ToListAsync();
    }

    /// <summary>
    /// Get orders within date range.
    /// 
    /// MongoDB: db.orders.find({ createdAt: { $gte: start, $lte: end } })
    /// SQL: SELECT * FROM Orders WHERE CreatedAt BETWEEN @start AND @end
    /// </summary>
    public async Task<List<Order>> GetOrdersInDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var filter = Builders<Order>.Filter.And(
            Builders<Order>.Filter.Gte(o => o.CreatedAt, startDate),
            Builders<Order>.Filter.Lte(o => o.CreatedAt, endDate)
        );
        
        return await _orders.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Search orders by embedded item name.
    /// 
    /// MongoDB: db.orders.find({ "items.name": { $regex: /laptop/i } })
    /// SQL equivalent would require JOIN with OrderItems table
    /// 
    /// MongoDB advantage: Query embedded arrays directly without joins!
    /// </summary>
    public async Task<List<Order>> SearchByItemNameAsync(string itemName)
    {
        var filter = Builders<Order>.Filter.ElemMatch(
            o => o.Items,
            Builders<OrderItem>.Filter.Regex(i => i.Name, new BsonRegularExpression(itemName, "i"))
        );
        
        return await _orders.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Find orders containing a specific product.
    /// 
    /// MongoDB: db.orders.find({ "items.productId": "..." })
    /// </summary>
    public async Task<List<Order>> GetOrdersContainingProductAsync(string productId)
    {
        var filter = Builders<Order>.Filter.ElemMatch(
            o => o.Items,
            Builders<OrderItem>.Filter.Eq(i => i.ProductId, productId)
        );
        
        return await _orders.Find(filter).ToListAsync();
    }

    #endregion

    #region UPDATE Operations

    /// <summary>
    /// Update order status.
    /// 
    /// MongoDB: db.orders.updateOne({ _id: id }, { $set: { status: "Shipped", updatedAt: new Date() } })
    /// SQL: UPDATE Orders SET Status = 'Shipped', UpdatedAt = GETDATE() WHERE Id = @id
    /// </summary>
    public async Task<bool> UpdateStatusAsync(string orderId, OrderStatus newStatus)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
        
        var updateBuilder = Builders<Order>.Update
            .Set(o => o.Status, newStatus)
            .Set(o => o.UpdatedAt, DateTime.UtcNow);
        
        // Set shipped/delivered dates based on status
        if (newStatus == OrderStatus.Shipped)
        {
            updateBuilder = updateBuilder.Set(o => o.ShippedAt, DateTime.UtcNow);
        }
        else if (newStatus == OrderStatus.Delivered)
        {
            updateBuilder = updateBuilder.Set(o => o.DeliveredAt, DateTime.UtcNow);
        }
        
        var result = await _orders.UpdateOneAsync(filter, updateBuilder);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Add item to existing order.
    /// 
    /// MongoDB: db.orders.updateOne({ _id: id }, { $push: { items: newItem } })
    /// SQL: Would require INSERT INTO OrderItems (...)
    /// 
    /// $push operator adds element to array atomically!
    /// </summary>
    public async Task<bool> AddItemToOrderAsync(string orderId, OrderItem newItem)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
        
        // First, add the item to the array
        var update = Builders<Order>.Update
            .Push(o => o.Items, newItem)
            .Inc(o => o.TotalAmount, newItem.Subtotal)  // Increment total
            .Set(o => o.UpdatedAt, DateTime.UtcNow);
        
        var result = await _orders.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Remove item from order.
    /// 
    /// MongoDB: db.orders.updateOne({ _id: id }, { $pull: { items: { productId: "..." } } })
    /// SQL: DELETE FROM OrderItems WHERE OrderId = @orderId AND ProductId = @productId
    /// 
    /// $pull removes elements matching condition from array.
    /// </summary>
    public async Task<bool> RemoveItemFromOrderAsync(string orderId, string productId)
    {
        // First get the order to find the item subtotal
        var order = await GetByIdAsync(orderId);
        if (order == null) return false;
        
        var item = order.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null) return false;
        
        var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
        
        var update = Builders<Order>.Update
            .PullFilter(o => o.Items, i => i.ProductId == productId)
            .Inc(o => o.TotalAmount, -item.Subtotal)
            .Set(o => o.UpdatedAt, DateTime.UtcNow);
        
        var result = await _orders.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Update quantity of specific item in order.
    /// 
    /// MongoDB: db.orders.updateOne(
    ///   { _id: id, "items.productId": "..." },
    ///   { $set: { "items.$.quantity": newQty } }
    /// )
    /// 
    /// The $ positional operator updates the first matching array element!
    /// </summary>
    public async Task<bool> UpdateItemQuantityAsync(string orderId, string productId, int newQuantity, decimal newSubtotal)
    {
        var filter = Builders<Order>.Filter.And(
            Builders<Order>.Filter.Eq(o => o.Id, orderId),
            Builders<Order>.Filter.ElemMatch(o => o.Items, i => i.ProductId == productId)
        );
        
        // Use positional $ operator to update matched array element
        var update = Builders<Order>.Update
            .Set("items.$.quantity", newQuantity)
            .Set("items.$.subtotal", newSubtotal)
            .Set(o => o.UpdatedAt, DateTime.UtcNow);
        
        var result = await _orders.UpdateOneAsync(filter, update);
        
        // Recalculate total
        if (result.ModifiedCount > 0)
        {
            await RecalculateTotalAsync(orderId);
        }
        
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Recalculate order total from items.
    /// 
    /// Uses aggregation to sum item subtotals.
    /// </summary>
    private async Task RecalculateTotalAsync(string orderId)
    {
        var order = await GetByIdAsync(orderId);
        if (order == null) return;
        
        var newTotal = order.Items.Sum(i => i.Subtotal);
        
        var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
        var update = Builders<Order>.Update.Set(o => o.TotalAmount, newTotal);
        
        await _orders.UpdateOneAsync(filter, update);
    }

    #endregion

    #region DELETE Operations

    /// <summary>
    /// Soft delete order (recommended).
    /// </summary>
    public async Task<bool> SoftDeleteAsync(string orderId)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
        var update = Builders<Order>.Update
            .Set(o => o.IsDeleted, true)
            .Set(o => o.UpdatedAt, DateTime.UtcNow);
        
        var result = await _orders.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    /// <summary>
    /// Delete cancelled orders older than specified date.
    /// 
    /// MongoDB: db.orders.deleteMany({ status: "Cancelled", createdAt: { $lt: date } })
    /// </summary>
    public async Task<long> DeleteOldCancelledOrdersAsync(DateTime cutoffDate)
    {
        var filter = Builders<Order>.Filter.And(
            Builders<Order>.Filter.Eq(o => o.Status, OrderStatus.Cancelled),
            Builders<Order>.Filter.Lt(o => o.CreatedAt, cutoffDate)
        );
        
        var result = await _orders.DeleteManyAsync(filter);
        return result.DeletedCount;
    }

    #endregion

    #region AGGREGATION Examples

    /// <summary>
    /// Get total revenue per status.
    /// 
    /// MongoDB Aggregation:
    /// db.orders.aggregate([
    ///   { $group: { _id: "$status", totalRevenue: { $sum: "$totalAmount" }, count: { $sum: 1 } } }
    /// ])
    /// 
    /// SQL: SELECT Status, SUM(TotalAmount), COUNT(*) FROM Orders GROUP BY Status
    /// </summary>
    public async Task<List<BsonDocument>> GetRevenueByStatusAsync()
    {
        var pipeline = new[]
        {
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$status" },
                { "totalRevenue", new BsonDocument("$sum", "$totalAmount") },
                { "orderCount", new BsonDocument("$sum", 1) }
            }),
            new BsonDocument("$sort", new BsonDocument("totalRevenue", -1))
        };
        
        return await _orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
    }

    /// <summary>
    /// Get monthly revenue report.
    /// 
    /// MongoDB Aggregation with date operators:
    /// db.orders.aggregate([
    ///   { $match: { status: { $ne: "Cancelled" } } },
    ///   { $group: {
    ///       _id: { year: { $year: "$createdAt" }, month: { $month: "$createdAt" } },
    ///       revenue: { $sum: "$totalAmount" },
    ///       orderCount: { $sum: 1 }
    ///   }}
    /// ])
    /// 
    /// SQL: SELECT YEAR(CreatedAt), MONTH(CreatedAt), SUM(TotalAmount) 
    ///      FROM Orders WHERE Status != 'Cancelled' GROUP BY YEAR(CreatedAt), MONTH(CreatedAt)
    /// </summary>
    public async Task<List<BsonDocument>> GetMonthlyRevenueAsync()
    {
        var pipeline = new[]
        {
            new BsonDocument("$match", new BsonDocument("status", new BsonDocument("$ne", "Cancelled"))),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", new BsonDocument
                    {
                        { "year", new BsonDocument("$year", "$createdAt") },
                        { "month", new BsonDocument("$month", "$createdAt") }
                    }
                },
                { "revenue", new BsonDocument("$sum", "$totalAmount") },
                { "orderCount", new BsonDocument("$sum", 1) },
                { "avgOrderValue", new BsonDocument("$avg", "$totalAmount") }
            }),
            new BsonDocument("$sort", new BsonDocument
            {
                { "_id.year", -1 },
                { "_id.month", -1 }
            })
        };
        
        return await _orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
    }

    /// <summary>
    /// Get top selling products from orders.
    /// 
    /// MongoDB Aggregation with $unwind:
    /// db.orders.aggregate([
    ///   { $unwind: "$items" },
    ///   { $group: { _id: "$items.productId", totalQuantity: { $sum: "$items.quantity" } } },
    ///   { $sort: { totalQuantity: -1 } },
    ///   { $limit: 10 }
    /// ])
    /// 
    /// $unwind "flattens" the items array so we can aggregate across all items.
    /// </summary>
    public async Task<List<BsonDocument>> GetTopSellingProductsAsync(int limit = 10)
    {
        var pipeline = new[]
        {
            new BsonDocument("$unwind", "$items"),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", new BsonDocument
                    {
                        { "productId", "$items.productId" },
                        { "name", "$items.name" }
                    }
                },
                { "totalQuantity", new BsonDocument("$sum", "$items.quantity") },
                { "totalRevenue", new BsonDocument("$sum", "$items.subtotal") }
            }),
            new BsonDocument("$sort", new BsonDocument("totalQuantity", -1)),
            new BsonDocument("$limit", limit)
        };
        
        return await _orders.Aggregate<BsonDocument>(pipeline).ToListAsync();
    }

    #endregion
}

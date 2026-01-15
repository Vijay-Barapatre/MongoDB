# Module 6: Transactions

## 🎯 What You'll Learn
- ACID in MongoDB
- Multi-document transactions
- When to use transactions
- Rollback behavior

---

## 📖 ACID in MongoDB

| Property | MongoDB Support |
|----------|-----------------|
| **Atomicity** | Single doc: Always. Multi-doc: With transactions |
| **Consistency** | Schema validation, constraints |
| **Isolation** | Snapshot isolation in transactions |
| **Durability** | Write concern configuration |

---

## 🔄 Multi-Document Transactions

### Basic Transaction Pattern

```javascript
// mongosh
const session = db.getMongo().startSession();
session.startTransaction();

try {
    // 1. Create order
    db.orders.insertOne({
        orderNumber: "ORD-001",
        customerId: ObjectId("..."),
        items: [...],
        totalAmount: 75000
    }, { session });
    
    // 2. Update inventory
    db.products.updateOne(
        { sku: "ELEC-001" },
        { $inc: { stock: -1 } },
        { session }
    );
    
    // Commit - both operations persist
    session.commitTransaction();
} catch (error) {
    // Rollback - neither operation persists
    session.abortTransaction();
} finally {
    session.endSession();
}
```

### C# Transaction Example

```csharp
using var session = await client.StartSessionAsync();
session.StartTransaction();

try
{
    // Create order
    await _orders.InsertOneAsync(session, order);
    
    // Update inventory
    var filter = Builders<Product>.Filter.Eq(p => p.Sku, "ELEC-001");
    var update = Builders<Product>.Update.Inc(p => p.Stock, -1);
    await _products.UpdateOneAsync(session, filter, update);
    
    await session.CommitTransactionAsync();
}
catch
{
    await session.AbortTransactionAsync();
    throw;
}
```

---

## ⚠️ When to Use Transactions

### Use Transactions ✅
- Create order + update inventory
- Transfer funds between accounts
- Multi-collection consistency required

### Avoid Transactions ❌
- Single document updates (already atomic)
- Read-only operations
- High-throughput scenarios (performance cost)

---

## 💡 Best Practices

1. **Keep transactions short** - Reduce lock time
2. **Retry on transient errors** - Network issues
3. **Design to minimize need** - Embed when possible
4. **Requires replica set** - Not available on standalone

---

## ➡️ Next: [07_performance.md](07_performance.md)

# Module 3: Indexing

## 🎯 What You'll Learn
- Why indexes matter
- Types of indexes
- Compound index ordering
- TTL indexes for data expiration
- explain() for query analysis

---

## 📖 Why Indexes Matter

Without an index, MongoDB must scan every document (collection scan). With an index, MongoDB can quickly locate documents.

```
Without Index: O(n) - Scan all documents
With Index:    O(log n) - B-tree lookup
```

### Real-World Impact

| Scenario | Without Index | With Index |
|----------|---------------|------------|
| 1 million docs | ~1 second | ~1 ms |
| 10 million docs | ~10 seconds | ~1 ms |
| 100 million docs | ~100 seconds | ~1 ms |

---

## 📇 Types of Indexes

### 1. Single Field Index

```javascript
// Create index on email field
db.customers.createIndex({ email: 1 })

// SQL Equivalent:
// CREATE INDEX idx_email ON Customers(email)

// Query that uses this index:
db.customers.find({ email: "rahul@email.com" })
```

### 2. Unique Index

```javascript
// Ensure no duplicate emails
db.customers.createIndex(
    { email: 1 },
    { unique: true }
)

// SQL Equivalent:
// CREATE UNIQUE INDEX idx_email ON Customers(email)
```

### 3. Compound Index

```javascript
// Index on status AND createdAt
db.orders.createIndex({ status: 1, createdAt: -1 })

// Supports these queries efficiently:
db.orders.find({ status: "Pending" })  // ✅
db.orders.find({ status: "Pending" }).sort({ createdAt: -1 })  // ✅
db.orders.find({ status: "Pending", createdAt: { $gt: date } })  // ✅

// Does NOT efficiently support:
db.orders.find({ createdAt: { $gt: date } })  // ❌ Status must come first!
```

### ⚠️ Compound Index Order Matters!

```javascript
// Index: { status: 1, createdAt: -1 }

// ✅ EFFICIENT - Uses index (left-to-right prefix)
db.orders.find({ status: "Pending" })
db.orders.find({ status: "Pending", createdAt: { $gt: date } })

// ❌ INEFFICIENT - Cannot use index
db.orders.find({ createdAt: { $gt: date } })  // Skip status = no index

// Rule: Query fields must match index prefix from LEFT to RIGHT
```

### 4. Multi-key Index (Arrays)

```javascript
// Index on array field
db.products.createIndex({ tags: 1 })

// Efficiently finds products with specific tag
db.products.find({ tags: "electronics" })
```

### 5. Text Index

```javascript
// Full-text search index
db.products.createIndex({ name: "text", description: "text" })

// Search query
db.products.find({ $text: { $search: "laptop wireless" } })

// Note: Only ONE text index per collection!
```

### 6. TTL Index (Time-To-Live)

```javascript
// Auto-delete documents after expiration
db.audit_logs.createIndex(
    { expiresAt: 1 },
    { expireAfterSeconds: 0 }
)

// Document will be deleted when expiresAt < current time
db.audit_logs.insertOne({
    action: "login",
    timestamp: new Date(),
    expiresAt: new Date(Date.now() + 30*24*60*60*1000)  // 30 days
})
```

---

## 🔍 Using explain() for Query Analysis

### Check if Query Uses Index

```javascript
// Run query with explain
db.orders.find({ status: "Pending" }).explain("executionStats")
```

### Key Fields to Check

| Field | Good Value | Bad Value |
|-------|------------|-----------|
| `winningPlan.stage` | `IXSCAN` (index) | `COLLSCAN` (full scan) |
| `totalDocsExamined` | Close to `nReturned` | Much higher than `nReturned` |
| `executionTimeMillis` | Low | High |

### Example Output Analysis

```javascript
// Good Query (uses index)
{
    "winningPlan": {
        "stage": "IXSCAN",  // ✅ Using index
        "indexName": "idx_status_createdAt"
    },
    "executionStats": {
        "nReturned": 50,
        "totalDocsExamined": 50,  // ✅ Examined only what was returned
        "executionTimeMillis": 1
    }
}

// Bad Query (collection scan)
{
    "winningPlan": {
        "stage": "COLLSCAN"  // ❌ Scanning all documents!
    },
    "executionStats": {
        "nReturned": 50,
        "totalDocsExamined": 100000,  // ❌ Examined 100k to find 50!
        "executionTimeMillis": 500
    }
}
```

---

## 🛠️ Index Management

### List All Indexes

```javascript
db.customers.getIndexes()
```

### Drop Index

```javascript
// By name
db.customers.dropIndex("idx_email")

// All indexes except _id
db.customers.dropIndexes()
```

### Get Index Stats

```javascript
// Usage statistics
db.customers.aggregate([{ $indexStats: {} }])
```

---

## 💡 Best Practices

### DO ✅

1. **Index fields used in queries** - WHERE, ORDER BY equivalents
2. **Create compound indexes** for queries with multiple conditions
3. **Put equality matches first** in compound indexes
4. **Monitor with explain()** before and after adding indexes
5. **Use covered queries** when possible (index contains all needed fields)

### DON'T ❌

1. **Over-index** - Each index slows down writes
2. **Create redundant indexes** - `{a:1}` is redundant if `{a:1, b:1}` exists
3. **Index low-cardinality fields alone** - e.g., boolean `isActive`
4. **Forget to remove unused indexes**

---

## 🧠 Practice Questions

### Exercise 1: Performance Comparison
Run a query without and with an index. Compare execution times.

<details>
<summary>✅ Solution</summary>

```javascript
// Without index
db.orders.find({ status: "Pending" }).explain("executionStats")
// Note: COLLSCAN, high totalDocsExamined

// Create index
db.orders.createIndex({ status: 1 })

// With index
db.orders.find({ status: "Pending" }).explain("executionStats")
// Note: IXSCAN, low totalDocsExamined
```
</details>

---

### Exercise 2: Compound Index Order
Create a compound index for: "Find orders by customer sorted by date"

<details>
<summary>✅ Solution</summary>

```javascript
// Index supports: find by customerId, sort by createdAt
db.orders.createIndex({ customerId: 1, createdAt: -1 })

// Query uses this index:
db.orders.find({ customerId: ObjectId("...") }).sort({ createdAt: -1 })
```
</details>

---

### Exercise 3: Identify Unused Indexes
Find and remove unused indexes.

<details>
<summary>✅ Solution</summary>

```javascript
// Check index usage
db.orders.aggregate([{ $indexStats: {} }])

// Look for indexes with low 'accesses.ops' count
// Drop unused ones:
db.orders.dropIndex("unused_index_name")
```
</details>

---

## ➡️ Next Steps

Continue to [04_aggregation.md](04_aggregation.md) for the aggregation framework.

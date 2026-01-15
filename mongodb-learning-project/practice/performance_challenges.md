# Performance Challenges

## 🎯 Optimize MongoDB Queries

---

## Challenge 1: Identify Slow Query

Analyze this query:
```javascript
db.orders.find({ createdAt: { $gt: new Date("2024-01-01") } })
```

### Task
Run explain() and identify the issue.

<details>
<summary>✅ Solution</summary>

```javascript
// Run explain
db.orders.find({ createdAt: { $gt: new Date("2024-01-01") } })
    .explain("executionStats")

// Look for:
// "stage": "COLLSCAN" = BAD (full collection scan)
// totalDocsExamined >> nReturned = BAD

// Fix: Add index
db.orders.createIndex({ createdAt: -1 })

// Verify improvement
db.orders.find({ createdAt: { $gt: new Date("2024-01-01") } })
    .explain("executionStats")
// Now should show: "stage": "IXSCAN"
```
</details>

---

## Challenge 2: Fix Index Order

Given index: `{ createdAt: -1, status: 1 }`

Which queries use this index efficiently?

```javascript
// Query A
db.orders.find({ status: "Pending" })

// Query B  
db.orders.find({ createdAt: { $gt: date } })

// Query C
db.orders.find({ createdAt: { $gt: date }, status: "Pending" })
```

<details>
<summary>✅ Solution</summary>

- **Query A**: ❌ Cannot use index (status is not prefix)
- **Query B**: ✅ Uses index (createdAt is prefix)
- **Query C**: ✅ Uses index (both fields in order)

**Better index for Query A**: `{ status: 1, createdAt: -1 }`
</details>

---

## Challenge 3: Optimize Pagination

This query is slow for large offsets:
```javascript
db.orders.find().skip(100000).limit(10)
```

### Task
Implement cursor-based pagination.

<details>
<summary>✅ Solution</summary>

```javascript
// BAD: Offset pagination (slow at large offsets)
db.orders.find().skip(100000).limit(10)

// GOOD: Cursor pagination
// First page
db.orders.find().sort({ _id: 1 }).limit(10)

// Next page (use last _id from previous page)
db.orders.find({ _id: { $gt: lastId } }).sort({ _id: 1 }).limit(10)

// Benefits:
// - Consistent O(1) performance
// - No skipping documents
// - Works well with indexes
```
</details>

---

## Challenge 4: Reduce Data Transfer

This query returns too much data:
```javascript
db.orders.find({ status: "Pending" })
```

### Task
Return only needed fields.

<details>
<summary>✅ Solution</summary>

```javascript
// BAD: Returns all fields
db.orders.find({ status: "Pending" })

// GOOD: Projection - only needed fields
db.orders.find(
    { status: "Pending" },
    { orderNumber: 1, totalAmount: 1, createdAt: 1 }
)

// BONUS: Covered query (all fields in index)
db.orders.createIndex({ status: 1, orderNumber: 1, totalAmount: 1, createdAt: 1 })
// Query only uses index, never touches documents!
```
</details>

---

## Challenge 5: Optimize Aggregation

This aggregation is slow:
```javascript
db.orders.aggregate([
    { $lookup: { from: "customers", ... } },
    { $match: { status: "Pending" } }
])
```

### Task
Reorder stages for better performance.

<details>
<summary>✅ Solution</summary>

```javascript
// BAD: $lookup BEFORE $match
// Joins ALL orders, then filters
db.orders.aggregate([
    { $lookup: { from: "customers", ... } },  // Expensive!
    { $match: { status: "Pending" } }
])

// GOOD: $match BEFORE $lookup  
// Filter first, then join fewer documents
db.orders.aggregate([
    { $match: { status: "Pending" } },        // Filter first!
    { $lookup: { from: "customers", ... } }   // Join less data
])

// Rule: Put $match as early as possible
```
</details>

---

## Challenge 6: Index Statistics

Find unused indexes.

<details>
<summary>✅ Solution</summary>

```javascript
// Get index usage statistics
db.orders.aggregate([{ $indexStats: {} }])

// Look for indexes with low 'accesses.ops'
// If 0 or very low after significant time, consider dropping

// Drop unused index
db.orders.dropIndex("unused_index_name")

// Benefits:
// - Faster writes (fewer indexes to update)
// - Less storage
// - Less memory for index cache
```
</details>

---

## Challenge 7: Schema Optimization

This document structure causes performance issues:
```javascript
{
    _id: ObjectId,
    userId: "user1",
    notifications: [/* 10000 items */]
}
```

### Task
Redesign for better performance.

<details>
<summary>✅ Solution</summary>

```javascript
// BAD: Unbounded array
// - Document grows without limit
// - Can hit 16MB limit
// - Slow to query/update

// GOOD: Separate collection
// User document
{ _id: "user1", name: "Rahul" }

// Notifications collection
{ userId: "user1", message: "...", createdAt: Date, read: false }
{ userId: "user1", message: "...", createdAt: Date, read: true }

// With index
db.notifications.createIndex({ userId: 1, createdAt: -1 })

// Query unread
db.notifications.find({ userId: "user1", read: false })
    .sort({ createdAt: -1 })
    .limit(20)
```
</details>

---

## Challenge 8: Compare MongoDB vs SQL

Analyze performance differences:

| Scenario | SQL Approach | MongoDB Approach |
|----------|-------------|------------------|
| Get order with items | JOIN | Embedded (faster) |
| Get customer's orders | JOIN | Index on customerId |
| Full-text search | LIKE/FULLTEXT | Text index |

<details>
<summary>✅ Analysis</summary>

**Embedded (MongoDB wins)**:
- Single document read vs JOIN
- Already "pre-joined"
- Atomic updates

**References (Similar)**:
- Both need index on foreign key
- MongoDB uses $lookup, SQL uses JOIN
- Performance depends on data size

**Full-text (MongoDB wins)**:
- Native text indexes
- Weighted scoring
- Language-aware stemming
</details>

---

## 🎯 Final Challenge: End-to-End Optimization

Given this slow dashboard query:

```javascript
db.orders.aggregate([
    { $lookup: { from: "customers", localField: "customerId", foreignField: "_id", as: "customer" } },
    { $unwind: "$customer" },
    { $match: { "customer.address.city": "Mumbai", status: "Delivered" } },
    { $group: { _id: "$customer.name", total: { $sum: "$totalAmount" } } },
    { $sort: { total: -1 } },
    { $limit: 10 }
])
```

### Task
Optimize for < 100ms response.

<details>
<summary>✅ Solution</summary>

```javascript
// APPROACH 1: Reorder stages
db.orders.aggregate([
    { $match: { status: "Delivered" } },  // Filter FIRST
    { $lookup: { ... } },
    { $unwind: "$customer" },
    { $match: { "customer.address.city": "Mumbai" } },
    { $group: { ... } },
    { $sort: { total: -1 } },
    { $limit: 10 }
])

// APPROACH 2: Denormalize (best for read-heavy)
// Store customerCity in order document
{
    status: "Delivered",
    customerCity: "Mumbai",  // Denormalized
    customerName: "Rahul",   // Denormalized
    totalAmount: 5000
}

// Then no $lookup needed!
db.orders.aggregate([
    { $match: { status: "Delivered", customerCity: "Mumbai" } },
    { $group: { _id: "$customerName", total: { $sum: "$totalAmount" } } },
    { $sort: { total: -1 } },
    { $limit: 10 }
])

// With compound index:
db.orders.createIndex({ status: 1, customerCity: 1 })
```
</details>

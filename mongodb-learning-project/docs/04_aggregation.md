# Module 4: Aggregation Framework

## 🎯 What You'll Learn
- Aggregation pipeline concept
- Common stages: $match, $group, $project
- Joining data with $lookup
- Flattening arrays with $unwind
- SQL GROUP BY/JOIN equivalents

---

## 📖 What is the Aggregation Framework?

The aggregation framework processes documents through a **pipeline** of stages. Each stage transforms the documents as they pass through.

```
Documents → [$match] → [$group] → [$sort] → [$project] → Results
            (filter)   (group)    (sort)    (shape)
```

---

## 🔧 Common Pipeline Stages

| Stage | Description | SQL Equivalent |
|-------|-------------|----------------|
| `$match` | Filter documents | WHERE |
| `$group` | Group and aggregate | GROUP BY |
| `$project` | Shape output | SELECT |
| `$sort` | Sort results | ORDER BY |
| `$limit` | Limit results | LIMIT |
| `$skip` | Skip results | OFFSET |
| `$lookup` | Join collections | JOIN |
| `$unwind` | Flatten arrays | UNNEST |
| `$count` | Count documents | COUNT(*) |

---

## 📊 $group - Aggregating Data

### Basic Group By

```javascript
// MongoDB
db.orders.aggregate([
    {
        $group: {
            _id: "$status",           // Group by status
            count: { $sum: 1 },       // Count documents
            totalRevenue: { $sum: "$totalAmount" }
        }
    }
])

// SQL Equivalent:
// SELECT status, COUNT(*), SUM(totalAmount)
// FROM Orders
// GROUP BY status
```

### Accumulator Operators

| Operator | Description | Example |
|----------|-------------|---------|
| `$sum` | Sum values | `{ $sum: "$price" }` |
| `$avg` | Average | `{ $avg: "$rating" }` |
| `$min` | Minimum | `{ $min: "$price" }` |
| `$max` | Maximum | `{ $max: "$price" }` |
| `$first` | First in group | `{ $first: "$name" }` |
| `$last` | Last in group | `{ $last: "$name" }` |
| `$push` | Collect into array | `{ $push: "$item" }` |
| `$addToSet` | Collect unique | `{ $addToSet: "$category" }` |

### Monthly Revenue Report

```javascript
db.orders.aggregate([
    // 1. Filter out cancelled orders
    { $match: { status: { $ne: "Cancelled" } } },
    
    // 2. Group by year and month
    {
        $group: {
            _id: {
                year: { $year: "$createdAt" },
                month: { $month: "$createdAt" }
            },
            revenue: { $sum: "$totalAmount" },
            orderCount: { $sum: 1 },
            avgOrderValue: { $avg: "$totalAmount" }
        }
    },
    
    // 3. Sort by date descending
    { $sort: { "_id.year": -1, "_id.month": -1 } }
])

// SQL Equivalent:
// SELECT YEAR(createdAt), MONTH(createdAt), 
//        SUM(totalAmount), COUNT(*), AVG(totalAmount)
// FROM Orders
// WHERE status != 'Cancelled'
// GROUP BY YEAR(createdAt), MONTH(createdAt)
// ORDER BY YEAR(createdAt) DESC, MONTH(createdAt) DESC
```

---

## 🔗 $lookup - Joining Collections

### Basic Join

```javascript
db.orders.aggregate([
    {
        $lookup: {
            from: "customers",       // Collection to join
            localField: "customerId", // Field in orders
            foreignField: "_id",      // Field in customers
            as: "customer"           // Output array field
        }
    },
    { $unwind: "$customer" },        // Flatten the array
    {
        $project: {
            orderNumber: 1,
            totalAmount: 1,
            customerName: "$customer.name",
            customerEmail: "$customer.email"
        }
    }
])

// SQL Equivalent:
// SELECT o.orderNumber, o.totalAmount, c.name, c.email
// FROM Orders o
// JOIN Customers c ON o.customerId = c._id
```

### ⚠️ When NOT to Use $lookup

- **High-frequency queries**: $lookup is expensive
- **Large datasets**: Consider denormalization instead
- **Real-time requirements**: Embedding is faster

**Better Pattern**: Denormalize data (store customerName in order document)

---

## 📦 $unwind - Flattening Arrays

### Basic Unwind

```javascript
// Original document:
{ _id: 1, items: ["A", "B", "C"] }

// After $unwind:
{ _id: 1, items: "A" }
{ _id: 1, items: "B" }
{ _id: 1, items: "C" }
```

### Top Selling Products (from embedded items)

```javascript
db.orders.aggregate([
    // 1. Flatten items array
    { $unwind: "$items" },
    
    // 2. Group by product
    {
        $group: {
            _id: "$items.productId",
            productName: { $first: "$items.name" },
            totalQuantity: { $sum: "$items.quantity" },
            totalRevenue: { $sum: "$items.subtotal" }
        }
    },
    
    // 3. Sort by quantity descending
    { $sort: { totalQuantity: -1 } },
    
    // 4. Top 10
    { $limit: 10 }
])
```

---

## 🎨 $project - Shaping Output

### Select Specific Fields

```javascript
db.customers.aggregate([
    {
        $project: {
            name: 1,
            email: 1,
            _id: 0  // Exclude _id
        }
    }
])
```

### Computed Fields

```javascript
db.orders.aggregate([
    {
        $project: {
            orderNumber: 1,
            totalAmount: 1,
            itemCount: { $size: "$items" },  // Count array items
            year: { $year: "$createdAt" },   // Extract year
            isHighValue: { $gt: ["$totalAmount", 10000] }
        }
    }
])
```

---

## 🔄 Complete Pipeline Example

### Customer Order Summary with All Stats

```javascript
db.orders.aggregate([
    // 1. Filter - only delivered orders
    { $match: { status: "Delivered" } },
    
    // 2. Lookup customer details
    {
        $lookup: {
            from: "customers",
            localField: "customerId",
            foreignField: "_id",
            as: "customer"
        }
    },
    { $unwind: "$customer" },
    
    // 3. Group by customer
    {
        $group: {
            _id: "$customerId",
            customerName: { $first: "$customer.name" },
            customerEmail: { $first: "$customer.email" },
            orderCount: { $sum: 1 },
            totalSpent: { $sum: "$totalAmount" },
            avgOrderValue: { $avg: "$totalAmount" },
            firstOrder: { $min: "$createdAt" },
            lastOrder: { $max: "$createdAt" }
        }
    },
    
    // 4. Sort by total spent
    { $sort: { totalSpent: -1 } },
    
    // 5. Limit to top 10
    { $limit: 10 },
    
    // 6. Shape final output
    {
        $project: {
            _id: 0,
            customer: { name: "$customerName", email: "$customerEmail" },
            stats: {
                orders: "$orderCount",
                totalSpent: "$totalSpent",
                avgOrder: { $round: ["$avgOrderValue", 2] }
            }
        }
    }
])
```

---

## 🆚 SQL Comparisons

### GROUP BY with HAVING

```sql
-- SQL
SELECT status, COUNT(*), SUM(totalAmount)
FROM Orders
GROUP BY status
HAVING COUNT(*) > 10
```

```javascript
// MongoDB
db.orders.aggregate([
    {
        $group: {
            _id: "$status",
            count: { $sum: 1 },
            total: { $sum: "$totalAmount" }
        }
    },
    { $match: { count: { $gt: 10 } } }  // HAVING equivalent
])
```

### LEFT JOIN

```sql
-- SQL
SELECT c.*, o.orderNumber
FROM Customers c
LEFT JOIN Orders o ON c._id = o.customerId
```

```javascript
// MongoDB (preserveNullAndEmptyArrays = LEFT JOIN)
db.customers.aggregate([
    {
        $lookup: {
            from: "orders",
            localField: "_id",
            foreignField: "customerId",
            as: "orders"
        }
    },
    { $unwind: { path: "$orders", preserveNullAndEmptyArrays: true } }
])
```

---

## 🧠 Practice Questions

### Exercise 1: Total Revenue by Month
Calculate total revenue grouped by year and month.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $group: {
            _id: {
                year: { $year: "$createdAt" },
                month: { $month: "$createdAt" }
            },
            revenue: { $sum: "$totalAmount" }
        }
    },
    { $sort: { "_id.year": -1, "_id.month": -1 } }
])
```
</details>

---

### Exercise 2: Order Count by Status
Get count of orders for each status.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $group: {
            _id: "$status",
            count: { $sum: 1 }
        }
    },
    { $sort: { count: -1 } }
])
```
</details>

---

### Exercise 3: Average Order Value per Customer
Calculate average order value for each customer.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $group: {
            _id: "$customerId",
            avgOrderValue: { $avg: "$totalAmount" },
            orderCount: { $sum: 1 }
        }
    },
    { $sort: { avgOrderValue: -1 } }
])
```
</details>

---

### Exercise 4: Join Customer Name
Get orders with customer name using $lookup.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $limit: 10 },
    {
        $lookup: {
            from: "customers",
            localField: "customerId",
            foreignField: "_id",
            as: "customer"
        }
    },
    { $unwind: "$customer" },
    {
        $project: {
            orderNumber: 1,
            totalAmount: 1,
            customerName: "$customer.name"
        }
    }
])
```
</details>

---

## ➡️ Next Steps

Continue to [05_data_modeling.md](05_data_modeling.md) for schema design patterns.

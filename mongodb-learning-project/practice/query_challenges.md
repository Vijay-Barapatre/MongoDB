# Query Challenges

## 🎯 Real Interview-Level Query Problems

---

## Challenge 1: Date Range Queries

### Find orders from last 30 days
```javascript
// Your solution:
```

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({
    createdAt: { $gte: new Date(Date.now() - 30*24*60*60*1000) }
})
```
</details>

---

## Challenge 2: Complex Filters

### Find high-value pending orders from Mumbai customers
Orders must be:
- Status: Pending
- Amount > ₹5000
- Customer city: Mumbai

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $match: { status: "Pending", totalAmount: { $gt: 5000 } } },
    {
        $lookup: {
            from: "customers",
            localField: "customerId",
            foreignField: "_id",
            as: "customer"
        }
    },
    { $unwind: "$customer" },
    { $match: { "customer.address.city": "Mumbai" } }
])
```
</details>

---

## Challenge 3: Text Search

### Find products containing "laptop" or "wireless"

<details>
<summary>💡 Hint</summary>
Create a text index first, then use $text search.
</details>

<details>
<summary>✅ Solution</summary>

```javascript
// Create text index (one-time)
db.products.createIndex({ name: "text", description: "text" })

// Search
db.products.find({ $text: { $search: "laptop wireless" } })
```
</details>

---

## Challenge 4: Array Queries

### Find orders with more than 3 items

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({
    $expr: { $gt: [{ $size: "$items" }, 3] }
})
```
</details>

---

## Challenge 5: Sorting and Pagination

### Get page 3 of customers (10 per page) sorted by name

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.find({ isActive: true })
    .sort({ name: 1 })
    .skip(20)
    .limit(10)
```
</details>

---

## Challenge 6: Regex Search

### Find customers with email from gmail.com

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.find({
    email: { $regex: /@gmail\.com$/i }
})
```
</details>

---

## Challenge 7: Embedded Array Element

### Find orders containing product "ELEC-001"

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({
    "items.sku": "ELEC-001"
})
```
</details>

---

## Challenge 8: Distinct Values

### Get all unique cities from customers

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.distinct("address.city")
```
</details>

---

## Challenge 9: Count with Condition

### Count orders per status

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $group: { _id: "$status", count: { $sum: 1 } } },
    { $sort: { count: -1 } }
])
```
</details>

---

## Challenge 10: Explain Analysis

### Analyze this query's performance
```javascript
db.orders.find({ status: "Pending", createdAt: { $gt: new Date("2024-01-01") } })
```

<details>
<summary>✅ Solution</summary>

```javascript
// Run explain
db.orders.find({ 
    status: "Pending", 
    createdAt: { $gt: new Date("2024-01-01") } 
}).explain("executionStats")

// Check for:
// - IXSCAN vs COLLSCAN
// - totalDocsExamined vs nReturned
// - executionTimeMillis

// If COLLSCAN, add index:
db.orders.createIndex({ status: 1, createdAt: -1 })
```
</details>

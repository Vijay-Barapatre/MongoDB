# Module 8: Practice Questions

## 🎯 Interview-Level MongoDB Questions

---

### Q1: Find all orders above ₹10,000 for Mumbai customers

```javascript
db.orders.aggregate([
    { $match: { totalAmount: { $gt: 10000 } } },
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

---

### Q2: Monthly revenue excluding cancelled orders

```javascript
db.orders.aggregate([
    { $match: { status: { $ne: "Cancelled" } } },
    {
        $group: {
            _id: { year: { $year: "$createdAt" }, month: { $month: "$createdAt" } },
            revenue: { $sum: "$totalAmount" }
        }
    },
    { $sort: { "_id.year": -1, "_id.month": -1 } }
])
```

---

### Q3: Top 5 customers by total spending

```javascript
db.orders.aggregate([
    { $match: { status: "Delivered" } },
    {
        $group: {
            _id: "$customerId",
            totalSpent: { $sum: "$totalAmount" },
            orderCount: { $sum: 1 }
        }
    },
    { $sort: { totalSpent: -1 } },
    { $limit: 5 }
])
```

---

### Q4: Products never ordered

```javascript
db.products.aggregate([
    {
        $lookup: {
            from: "orders",
            localField: "_id",
            foreignField: "items.productId",
            as: "orders"
        }
    },
    { $match: { orders: { $size: 0 } } },
    { $project: { name: 1, sku: 1 } }
])
```

---

### Q5: Average order value by day of week

```javascript
db.orders.aggregate([
    {
        $group: {
            _id: { $dayOfWeek: "$createdAt" },
            avgOrder: { $avg: "$totalAmount" },
            count: { $sum: 1 }
        }
    },
    { $sort: { _id: 1 } }
])
```

---

### Q6: Orders with more than 3 items

```javascript
db.orders.find({
    $expr: { $gt: [{ $size: "$items" }, 3] }
})
```

---

### Q7: Update stock on order placement
```javascript
db.products.updateOne(
    { _id: productId, stock: { $gte: quantity } },
    { $inc: { stock: -quantity } }
)
// Check matchedCount to verify stock was available
```

---

### Q8: Find duplicate emails

```javascript
db.customers.aggregate([
    { $group: { _id: "$email", count: { $sum: 1 } } },
    { $match: { count: { $gt: 1 } } }
])
```

---

### Q9: Orders placed in last 7 days

```javascript
db.orders.find({
    createdAt: { $gte: new Date(Date.now() - 7*24*60*60*1000) }
})
```

---

### Q10: Revenue comparison: This month vs Last month

```javascript
const now = new Date();
const thisMonth = new Date(now.getFullYear(), now.getMonth(), 1);
const lastMonth = new Date(now.getFullYear(), now.getMonth() - 1, 1);

db.orders.aggregate([
    { $match: { createdAt: { $gte: lastMonth } } },
    {
        $group: {
            _id: { $month: "$createdAt" },
            revenue: { $sum: "$totalAmount" }
        }
    }
])
```

---

## ➡️ Next: [09_common_mistakes.md](09_common_mistakes.md)

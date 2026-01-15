# Aggregation Challenges

## 🎯 Master the Aggregation Framework

---

## Challenge 1: Monthly Revenue Report

Calculate total revenue by month (exclude cancelled orders).

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $match: { status: { $ne: "Cancelled" } } },
    {
        $group: {
            _id: {
                year: { $year: "$createdAt" },
                month: { $month: "$createdAt" }
            },
            revenue: { $sum: "$totalAmount" },
            orders: { $sum: 1 }
        }
    },
    { $sort: { "_id.year": -1, "_id.month": -1 } }
])
```
</details>

---

## Challenge 2: Orders by Status

Count and sum for each order status.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $group: {
            _id: "$status",
            count: { $sum: 1 },
            totalRevenue: { $sum: "$totalAmount" },
            avgOrder: { $avg: "$totalAmount" }
        }
    },
    { $sort: { count: -1 } }
])
```
</details>

---

## Challenge 3: Top 10 Selling Products

Find best sellers from embedded order items.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $unwind: "$items" },
    {
        $group: {
            _id: "$items.sku",
            name: { $first: "$items.name" },
            totalQty: { $sum: "$items.quantity" },
            revenue: { $sum: "$items.subtotal" }
        }
    },
    { $sort: { totalQty: -1 } },
    { $limit: 10 }
])
```
</details>

---

## Challenge 4: Customer Summary

Total spent and order count per customer.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $match: { status: "Delivered" } },
    {
        $group: {
            _id: "$customerId",
            name: { $first: "$customerName" },
            totalSpent: { $sum: "$totalAmount" },
            orderCount: { $sum: 1 },
            avgOrder: { $avg: "$totalAmount" }
        }
    },
    { $sort: { totalSpent: -1 } }
])
```
</details>

---

## Challenge 5: $lookup JOIN

Get orders with full customer details.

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
            as: "customerDetails"
        }
    },
    { $unwind: "$customerDetails" },
    {
        $project: {
            orderNumber: 1,
            totalAmount: 1,
            status: 1,
            customerName: "$customerDetails.name",
            customerEmail: "$customerDetails.email",
            customerCity: "$customerDetails.address.city"
        }
    }
])
```
</details>

---

## Challenge 6: Category Analysis

Revenue by product category.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $unwind: "$items" },
    {
        $lookup: {
            from: "products",
            localField: "items.productId",
            foreignField: "_id",
            as: "product"
        }
    },
    { $unwind: "$product" },
    {
        $group: {
            _id: "$product.category",
            revenue: { $sum: "$items.subtotal" },
            itemsSold: { $sum: "$items.quantity" }
        }
    },
    { $sort: { revenue: -1 } }
])
```
</details>

---

## Challenge 7: Day of Week Analysis

Average order value by day of week.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $group: {
            _id: { $dayOfWeek: "$createdAt" },
            avgOrder: { $avg: "$totalAmount" },
            count: { $sum: 1 }
        }
    },
    { $sort: { _id: 1 } },
    {
        $project: {
            dayOfWeek: {
                $switch: {
                    branches: [
                        { case: { $eq: ["$_id", 1] }, then: "Sunday" },
                        { case: { $eq: ["$_id", 2] }, then: "Monday" },
                        { case: { $eq: ["$_id", 3] }, then: "Tuesday" },
                        { case: { $eq: ["$_id", 4] }, then: "Wednesday" },
                        { case: { $eq: ["$_id", 5] }, then: "Thursday" },
                        { case: { $eq: ["$_id", 6] }, then: "Friday" },
                        { case: { $eq: ["$_id", 7] }, then: "Saturday" }
                    ]
                }
            },
            avgOrder: { $round: ["$avgOrder", 2] },
            count: 1
        }
    }
])
```
</details>

---

## Challenge 8: Bucket by Order Value

Group orders into value ranges.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $bucket: {
            groupBy: "$totalAmount",
            boundaries: [0, 1000, 5000, 10000, 50000, 100000],
            default: "100000+",
            output: {
                count: { $sum: 1 },
                revenue: { $sum: "$totalAmount" }
            }
        }
    }
])
```
</details>

---

## Challenge 9: Running Total (Window Function)

Calculate cumulative revenue by date.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    { $sort: { createdAt: 1 } },
    {
        $setWindowFields: {
            sortBy: { createdAt: 1 },
            output: {
                cumulativeRevenue: {
                    $sum: "$totalAmount",
                    window: { documents: ["unbounded", "current"] }
                }
            }
        }
    },
    { $limit: 20 }
])
```
</details>

---

## Challenge 10: Complex Pipeline

Build a dashboard summary with:
- Total orders
- Total revenue
- Average order value
- Top 3 products

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.aggregate([
    {
        $facet: {
            summary: [
                {
                    $group: {
                        _id: null,
                        totalOrders: { $sum: 1 },
                        totalRevenue: { $sum: "$totalAmount" },
                        avgOrder: { $avg: "$totalAmount" }
                    }
                }
            ],
            topProducts: [
                { $unwind: "$items" },
                {
                    $group: {
                        _id: "$items.name",
                        qty: { $sum: "$items.quantity" }
                    }
                },
                { $sort: { qty: -1 } },
                { $limit: 3 }
            ]
        }
    }
])
```
</details>

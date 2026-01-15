/**
 * MongoDB Aggregation Examples
 * ============================
 * Demonstrates the aggregation framework with real-world examples.
 * 
 * Usage:
 *   mongosh mongodb://localhost:27017/OrderManagementDB aggregations.js
 */

db = db.getSiblingDB('OrderManagementDB');

print("═══════════════════════════════════════════════════════════════");
print(" MONGODB AGGREGATION FRAMEWORK EXAMPLES");
print("═══════════════════════════════════════════════════════════════\n");

// ========================================
// 1. REVENUE BY STATUS (GROUP BY)
// ========================================
print("📊 Example 1: Revenue by Order Status");
print("   SQL: SELECT status, SUM(totalAmount), COUNT(*) FROM orders GROUP BY status\n");

const revenueByStatus = db.orders.aggregate([
    {
        $group: {
            _id: "$status",
            totalRevenue: { $sum: "$totalAmount" },
            orderCount: { $sum: 1 },
            avgOrderValue: { $avg: "$totalAmount" }
        }
    },
    { $sort: { totalRevenue: -1 } }
]).toArray();

print("   Status          | Revenue      | Orders | Avg Value");
print("   ─────────────────|──────────────|────────|──────────");
revenueByStatus.forEach(r => {
    const status = (r._id || 'null').padEnd(15);
    const revenue = `₹${r.totalRevenue.toLocaleString()}`.padEnd(12);
    const count = String(r.orderCount).padEnd(6);
    const avg = `₹${Math.round(r.avgOrderValue).toLocaleString()}`;
    print(`   ${status} | ${revenue} | ${count} | ${avg}`);
});
print();

// ========================================
// 2. MONTHLY REVENUE REPORT
// ========================================
print("📊 Example 2: Monthly Revenue Report");
print("   SQL: SELECT YEAR(createdAt), MONTH(createdAt), SUM(totalAmount)");
print("        FROM orders GROUP BY YEAR(createdAt), MONTH(createdAt)\n");

const monthlyRevenue = db.orders.aggregate([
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
    { $sort: { "_id.year": -1, "_id.month": -1 } },
    { $limit: 6 }
]).toArray();

print("   Period    | Revenue      | Orders");
print("   ──────────|──────────────|────────");
monthlyRevenue.forEach(r => {
    const period = `${r._id.year}/${String(r._id.month).padStart(2, '0')}`.padEnd(9);
    const revenue = `₹${r.revenue.toLocaleString()}`.padEnd(12);
    print(`   ${period} | ${revenue} | ${r.orders}`);
});
print();

// ========================================
// 3. TOP SELLING PRODUCTS ($unwind)
// ========================================
print("📊 Example 3: Top Selling Products");
print("   Uses $unwind to flatten the embedded items array\n");

const topProducts = db.orders.aggregate([
    { $unwind: "$items" },
    {
        $group: {
            _id: { productId: "$items.productId", name: "$items.name" },
            totalQuantity: { $sum: "$items.quantity" },
            totalRevenue: { $sum: "$items.subtotal" }
        }
    },
    { $sort: { totalQuantity: -1 } },
    { $limit: 5 }
]).toArray();

print("   Product                     | Qty Sold | Revenue");
print("   ────────────────────────────|──────────|──────────");
topProducts.forEach(p => {
    const name = (p._id.name || 'Unknown').substring(0, 26).padEnd(28);
    const qty = String(p.totalQuantity).padEnd(8);
    print(`   ${name} | ${qty} | ₹${p.totalRevenue.toLocaleString()}`);
});
print();

// ========================================
// 4. CUSTOMER ORDER SUMMARY ($lookup JOIN)
// ========================================
print("📊 Example 4: Customer Order Summary ($lookup = JOIN)");
print("   SQL: SELECT c.name, COUNT(o.id), SUM(o.totalAmount)");
print("        FROM customers c JOIN orders o ON c._id = o.customerId GROUP BY c._id\n");

const customerSummary = db.customers.aggregate([
    {
        $lookup: {
            from: "orders",
            localField: "_id",
            foreignField: "customerId",
            as: "orders"
        }
    },
    {
        $project: {
            name: 1,
            email: 1,
            orderCount: { $size: "$orders" },
            totalSpent: { $sum: "$orders.totalAmount" }
        }
    },
    { $sort: { totalSpent: -1 } },
    { $limit: 5 }
]).toArray();

print("   Customer              | Orders | Total Spent");
print("   ──────────────────────|────────|─────────────");
customerSummary.forEach(c => {
    const name = c.name.substring(0, 20).padEnd(20);
    const orders = String(c.orderCount).padEnd(6);
    print(`   ${name} | ${orders} | ₹${c.totalSpent.toLocaleString()}`);
});
print();

// ========================================
// 5. ORDERS BY CITY ($unwind address)
// ========================================
print("📊 Example 5: Orders by City");
print("   Aggregate orders grouped by shipping city\n");

const ordersByCity = db.orders.aggregate([
    {
        $group: {
            _id: "$shippingAddress.city",
            orderCount: { $sum: 1 },
            revenue: { $sum: "$totalAmount" }
        }
    },
    { $sort: { revenue: -1 } },
    { $limit: 5 }
]).toArray();

print("   City            | Orders | Revenue");
print("   ────────────────|────────|─────────────");
ordersByCity.forEach(c => {
    const city = (c._id || 'Unknown').substring(0, 14).padEnd(14);
    const orders = String(c.orderCount).padEnd(6);
    print(`   ${city} | ${orders} | ₹${c.revenue.toLocaleString()}`);
});
print();

// ========================================
// 6. CATEGORY ANALYSIS
// ========================================
print("📊 Example 6: Sales by Product Category");
print("   Which categories generate the most revenue?\n");

const categoryAnalysis = db.orders.aggregate([
    { $unwind: "$items" },
    {
        $lookup: {
            from: "products",
            localField: "items.productId",
            foreignField: "_id",
            as: "product"
        }
    },
    { $unwind: { path: "$product", preserveNullAndEmptyArrays: true } },
    {
        $group: {
            _id: "$product.category",
            itemsSold: { $sum: "$items.quantity" },
            revenue: { $sum: "$items.subtotal" }
        }
    },
    { $sort: { revenue: -1 } }
]).toArray();

print("   Category         | Items Sold | Revenue");
print("   ─────────────────|────────────|─────────────");
categoryAnalysis.forEach(c => {
    const cat = (c._id || 'Unknown').substring(0, 15).padEnd(15);
    const items = String(c.itemsSold).padEnd(10);
    print(`   ${cat} | ${items} | ₹${c.revenue.toLocaleString()}`);
});

print("\n═══════════════════════════════════════════════════════════════");
print(" AGGREGATION EXAMPLES COMPLETE!");
print("═══════════════════════════════════════════════════════════════");

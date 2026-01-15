/**
 * MongoDB Seed Data Script
 * ========================
 * Run this script in mongosh to populate the database with sample data.
 * 
 * Usage:
 *   mongosh mongodb://localhost:27017/OrderManagementDB seed_data.js
 * 
 * Or from mongosh:
 *   use OrderManagementDB
 *   load("scripts/seed_data.js")
 */

// Switch to database
db = db.getSiblingDB('OrderManagementDB');

print("🌱 Starting database seeding...\n");

// Drop existing collections
print("🗑️  Dropping existing collections...");
db.customers.drop();
db.products.drop();
db.orders.drop();
db.audit_logs.drop();
print("   ✅ Collections dropped\n");

// ========================================
// CUSTOMERS
// ========================================
print("👤 Inserting customers...");

const customers = [
    {
        name: "Rahul Sharma",
        email: "rahul.sharma@email.com",
        phone: "+91-98765-43210",
        address: { street: "123 MG Road", city: "Mumbai", state: "Maharashtra", pincode: "400001", country: "India" },
        createdAt: new Date(),
        isActive: true,
        schemaVersion: 1
    },
    {
        name: "Priya Patel",
        email: "priya.patel@email.com",
        phone: "+91-98765-43211",
        address: { street: "456 Brigade Road", city: "Bangalore", state: "Karnataka", pincode: "560001", country: "India" },
        createdAt: new Date(),
        isActive: true,
        schemaVersion: 1
    },
    {
        name: "Amit Kumar",
        email: "amit.kumar@email.com",
        phone: "+91-98765-43212",
        address: { street: "789 Connaught Place", city: "New Delhi", state: "Delhi", pincode: "110001", country: "India" },
        createdAt: new Date(),
        isActive: true,
        schemaVersion: 1
    },
    {
        name: "Sneha Reddy",
        email: "sneha.reddy@email.com",
        phone: "+91-98765-43213",
        address: { street: "321 Jubilee Hills", city: "Hyderabad", state: "Telangana", pincode: "500033", country: "India" },
        createdAt: new Date(),
        isActive: true,
        schemaVersion: 1
    },
    {
        name: "Vikram Singh",
        email: "vikram.singh@email.com",
        phone: "+91-98765-43214",
        address: { street: "654 Salt Lake", city: "Kolkata", state: "West Bengal", pincode: "700001", country: "India" },
        createdAt: new Date(),
        isActive: true,
        schemaVersion: 1
    }
];

db.customers.insertMany(customers);
print(`   ✅ Inserted ${customers.length} customers\n`);

// ========================================
// PRODUCTS
// ========================================
print("📦 Inserting products...");

const products = [
    { sku: "ELEC-001", name: "Laptop Pro 15", category: "Electronics", price: 75000, stock: 50, tags: ["laptop", "computer"], createdAt: new Date(), isActive: true },
    { sku: "ELEC-002", name: "Smartphone X", category: "Electronics", price: 45000, stock: 100, tags: ["phone", "mobile"], createdAt: new Date(), isActive: true },
    { sku: "ELEC-003", name: "Wireless Earbuds", category: "Electronics", price: 3500, stock: 200, tags: ["audio", "bluetooth"], createdAt: new Date(), isActive: true },
    { sku: "CLTH-001", name: "Cotton T-Shirt", category: "Clothing", price: 599, stock: 500, tags: ["casual", "summer"], createdAt: new Date(), isActive: true },
    { sku: "CLTH-002", name: "Denim Jeans", category: "Clothing", price: 1499, stock: 300, tags: ["denim", "casual"], createdAt: new Date(), isActive: true },
    { sku: "HOME-001", name: "Coffee Maker", category: "Home & Kitchen", price: 4500, stock: 80, tags: ["kitchen", "appliance"], createdAt: new Date(), isActive: true },
    { sku: "BOOK-001", name: "MongoDB: The Definitive Guide", category: "Books", price: 650, stock: 200, tags: ["technology", "database"], createdAt: new Date(), isActive: true },
    { sku: "BOOK-002", name: "Clean Code", category: "Books", price: 550, stock: 180, tags: ["technology", "programming"], createdAt: new Date(), isActive: true }
];

db.products.insertMany(products);
print(`   ✅ Inserted ${products.length} products\n`);

// ========================================
// ORDERS
// ========================================
print("🛒 Inserting orders...");

const customerIds = db.customers.find({}, { _id: 1 }).toArray().map(c => c._id);
const productList = db.products.find({}, { _id: 1, sku: 1, name: 1, price: 1 }).toArray();
const statuses = ["Pending", "Confirmed", "Processing", "Shipped", "Delivered", "Cancelled"];

const orders = [];
for (let i = 1; i <= 20; i++) {
    const customer = db.customers.findOne({ _id: customerIds[Math.floor(Math.random() * customerIds.length)] });
    const numItems = Math.floor(Math.random() * 3) + 1;
    const items = [];

    for (let j = 0; j < numItems; j++) {
        const prod = productList[Math.floor(Math.random() * productList.length)];
        const qty = Math.floor(Math.random() * 3) + 1;
        items.push({
            productId: prod._id,
            sku: prod.sku,
            name: prod.name,
            quantity: qty,
            price: prod.price,
            subtotal: prod.price * qty
        });
    }

    const totalAmount = items.reduce((sum, item) => sum + item.subtotal, 0);
    const orderDate = new Date(Date.now() - Math.floor(Math.random() * 90) * 24 * 60 * 60 * 1000);

    orders.push({
        orderNumber: `ORD-${orderDate.toISOString().slice(0, 10).replace(/-/g, '')}-${String(i).padStart(4, '0')}`,
        customerId: customer._id,
        customerName: customer.name,
        items: items,
        totalAmount: totalAmount,
        status: statuses[Math.floor(Math.random() * statuses.length)],
        shippingAddress: customer.address,
        createdAt: orderDate,
        updatedAt: orderDate,
        isDeleted: false,
        schemaVersion: 1
    });
}

db.orders.insertMany(orders);
print(`   ✅ Inserted ${orders.length} orders\n`);

// ========================================
// AUDIT LOGS (with TTL example)
// ========================================
print("📋 Inserting audit logs...");

const auditLogs = [
    { action: "Create", collection: "customers", performedBy: "system", details: { message: "Seeding" }, timestamp: new Date(), expiresAt: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000) },
    { action: "Create", collection: "products", performedBy: "system", details: { message: "Seeding" }, timestamp: new Date(), expiresAt: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000) },
    { action: "Create", collection: "orders", performedBy: "system", details: { message: "Seeding" }, timestamp: new Date(), expiresAt: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000) }
];

db.audit_logs.insertMany(auditLogs);
print(`   ✅ Inserted ${auditLogs.length} audit logs\n`);

// Summary
print("════════════════════════════════════════");
print(" SEEDING COMPLETE!");
print("════════════════════════════════════════");
print(`Customers: ${db.customers.countDocuments()}`);
print(`Products:  ${db.products.countDocuments()}`);
print(`Orders:    ${db.orders.countDocuments()}`);
print(`Logs:      ${db.audit_logs.countDocuments()}`);

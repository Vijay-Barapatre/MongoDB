/**
 * MongoDB Index Creation Script
 * =============================
 * Creates all recommended indexes for optimal performance.
 * 
 * Usage:
 *   mongosh mongodb://localhost:27017/OrderManagementDB indexes.js
 */

db = db.getSiblingDB('OrderManagementDB');

print("📇 Creating database indexes...\n");

// ========================================
// CUSTOMERS INDEXES
// ========================================
print("👤 Customer indexes...");

// Unique index on email
db.customers.createIndex(
    { email: 1 },
    { unique: true, name: "idx_email_unique" }
);
print("   ✅ idx_email_unique");

// Index on embedded address.city field
db.customers.createIndex(
    { "address.city": 1 },
    { name: "idx_address_city" }
);
print("   ✅ idx_address_city");

// Index for soft delete queries
db.customers.createIndex(
    { isActive: 1 },
    { name: "idx_isActive" }
);
print("   ✅ idx_isActive\n");

// ========================================
// PRODUCTS INDEXES
// ========================================
print("📦 Product indexes...");

// Unique index on SKU
db.products.createIndex(
    { sku: 1 },
    { unique: true, name: "idx_sku_unique" }
);
print("   ✅ idx_sku_unique");

// Compound index for category + price queries
// Supports: Find products in category sorted by price
db.products.createIndex(
    { category: 1, price: 1 },
    { name: "idx_category_price" }
);
print("   ✅ idx_category_price (compound)");

// Multi-key index on tags array
db.products.createIndex(
    { tags: 1 },
    { name: "idx_tags" }
);
print("   ✅ idx_tags (multi-key)");

// Text index for full-text search
db.products.createIndex(
    { name: "text", description: "text" },
    { name: "idx_text_search" }
);
print("   ✅ idx_text_search (text)\n");

// ========================================
// ORDERS INDEXES
// ========================================
print("🛒 Order indexes...");

// Unique index on order number
db.orders.createIndex(
    { orderNumber: 1 },
    { unique: true, name: "idx_orderNumber_unique" }
);
print("   ✅ idx_orderNumber_unique");

// Index for customer's orders
db.orders.createIndex(
    { customerId: 1 },
    { name: "idx_customerId" }
);
print("   ✅ idx_customerId");

// Compound index for status + date queries
db.orders.createIndex(
    { status: 1, createdAt: -1 },
    { name: "idx_status_createdAt" }
);
print("   ✅ idx_status_createdAt (compound)");

// Index on embedded items.productId
db.orders.createIndex(
    { "items.productId": 1 },
    { name: "idx_items_productId" }
);
print("   ✅ idx_items_productId");

// Index for high-value orders
db.orders.createIndex(
    { totalAmount: -1 },
    { name: "idx_totalAmount_desc" }
);
print("   ✅ idx_totalAmount_desc\n");

// ========================================
// AUDIT LOGS INDEXES (with TTL)
// ========================================
print("📋 Audit log indexes...");

// TTL Index - Documents auto-delete when expiresAt is reached!
db.audit_logs.createIndex(
    { expiresAt: 1 },
    { expireAfterSeconds: 0, name: "idx_expiresAt_ttl" }
);
print("   ✅ idx_expiresAt_ttl (TTL - auto-delete!)");

// Compound index for action + timestamp
db.audit_logs.createIndex(
    { action: 1, timestamp: -1 },
    { name: "idx_action_timestamp" }
);
print("   ✅ idx_action_timestamp\n");

// ========================================
// VERIFICATION
// ========================================
print("════════════════════════════════════════");
print(" INDEX CREATION COMPLETE!");
print("════════════════════════════════════════\n");

print("Verify with: db.collection.getIndexes()");
print("\nCustomers:");
db.customers.getIndexes().forEach(idx => print(`  - ${idx.name}: ${JSON.stringify(idx.key)}`));

print("\nProducts:");
db.products.getIndexes().forEach(idx => print(`  - ${idx.name}: ${JSON.stringify(idx.key)}`));

print("\nOrders:");
db.orders.getIndexes().forEach(idx => print(`  - ${idx.name}: ${JSON.stringify(idx.key)}`));

print("\nAudit Logs:");
db.audit_logs.getIndexes().forEach(idx => print(`  - ${idx.name}: ${JSON.stringify(idx.key)}`));

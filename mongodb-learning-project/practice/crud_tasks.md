# CRUD Practice Tasks

## 🎯 Hands-On Exercises

Complete these tasks using mongosh or the .NET application.

---

## Task 1: Insert Operations

### 1.1 Insert a Single Customer
Create a customer with name, email, phone, and address.

```javascript
// Your solution here
```

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.insertOne({
    name: "Test Customer",
    email: "test@example.com",
    phone: "+91-12345-67890",
    address: {
        street: "123 Test Street",
        city: "Mumbai",
        state: "Maharashtra",
        pincode: "400001"
    },
    isActive: true,
    createdAt: new Date()
})
```
</details>

### 1.2 Bulk Insert Products
Insert 5 products in a single operation.

<details>
<summary>✅ Solution</summary>

```javascript
db.products.insertMany([
    { sku: "TEST-001", name: "Product 1", category: "Test", price: 100, stock: 10 },
    { sku: "TEST-002", name: "Product 2", category: "Test", price: 200, stock: 20 },
    { sku: "TEST-003", name: "Product 3", category: "Test", price: 300, stock: 30 },
    { sku: "TEST-004", name: "Product 4", category: "Test", price: 400, stock: 40 },
    { sku: "TEST-005", name: "Product 5", category: "Test", price: 500, stock: 50 }
])
```
</details>

---

## Task 2: Query Operations

### 2.1 Find All Active Customers
```javascript
// SQL: SELECT * FROM Customers WHERE IsActive = 1
```

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.find({ isActive: true })
```
</details>

### 2.2 Find Orders Above ₹10,000
```javascript
// SQL: SELECT * FROM Orders WHERE TotalAmount > 10000
```

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({ totalAmount: { $gt: 10000 } })
```
</details>

### 2.3 Find Orders by Status (Pending OR Confirmed)
```javascript
// SQL: SELECT * FROM Orders WHERE Status IN ('Pending', 'Confirmed')
```

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({ status: { $in: ["Pending", "Confirmed"] } })
```
</details>

### 2.4 Find Customers in Mumbai
```javascript
// Query embedded address field
```

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.find({ "address.city": "Mumbai" })
```
</details>

---

## Task 3: Update Operations

### 3.1 Update Customer Phone
Update a specific customer's phone number.

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.updateOne(
    { email: "test@example.com" },
    { $set: { phone: "+91-99999-99999" } }
)
```
</details>

### 3.2 Bulk Update Order Status
Change all "Pending" orders to "Confirmed".

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.updateMany(
    { status: "Pending" },
    { $set: { status: "Confirmed", updatedAt: new Date() } }
)
```
</details>

### 3.3 Decrement Product Stock
Reduce stock by 5 for a specific product.

<details>
<summary>✅ Solution</summary>

```javascript
db.products.updateOne(
    { sku: "ELEC-001" },
    { $inc: { stock: -5 } }
)
```
</details>

---

## Task 4: Delete Operations

### 4.1 Soft Delete a Customer
Mark customer as inactive instead of deleting.

<details>
<summary>✅ Solution</summary>

```javascript
db.customers.updateOne(
    { email: "test@example.com" },
    { $set: { isActive: false, deletedAt: new Date() } }
)
```
</details>

### 4.2 Delete Old Cancelled Orders
Remove orders that are cancelled AND older than 1 year.

<details>
<summary>✅ Solution</summary>

```javascript
const oneYearAgo = new Date(Date.now() - 365*24*60*60*1000);

db.orders.deleteMany({
    status: "Cancelled",
    createdAt: { $lt: oneYearAgo }
})
```
</details>

---

## 🎯 Challenge: Complete Order Flow

Create a complete order flow:
1. Insert a new customer
2. Insert a new product
3. Create an order referencing both
4. Update product stock
5. Update order status to "Delivered"

<details>
<summary>✅ Solution</summary>

```javascript
// 1. Insert customer
const customer = db.customers.insertOne({
    name: "Challenge Customer",
    email: "challenge@test.com",
    isActive: true
});

// 2. Insert product  
const product = db.products.insertOne({
    sku: "CHAL-001",
    name: "Challenge Product",
    price: 1000,
    stock: 100
});

// 3. Create order
db.orders.insertOne({
    orderNumber: "ORD-CHALLENGE-001",
    customerId: customer.insertedId,
    items: [{
        productId: product.insertedId,
        name: "Challenge Product",
        quantity: 2,
        price: 1000,
        subtotal: 2000
    }],
    totalAmount: 2000,
    status: "Pending",
    createdAt: new Date()
});

// 4. Update stock
db.products.updateOne(
    { _id: product.insertedId },
    { $inc: { stock: -2 } }
);

// 5. Update order status
db.orders.updateOne(
    { orderNumber: "ORD-CHALLENGE-001" },
    { $set: { status: "Delivered", updatedAt: new Date() } }
);
```
</details>

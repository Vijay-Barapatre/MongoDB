# Module 2: CRUD Operations

## 🎯 What You'll Learn
- Create (Insert) operations
- Read (Find) operations with query operators
- Update operations ($set, $inc, $push, etc.)
- Delete operations
- SQL equivalents for each operation

---

## 📝 CREATE Operations

### Insert One Document

```javascript
// MongoDB
db.customers.insertOne({
    name: "Rahul Sharma",
    email: "rahul@email.com",
    phone: "+91-98765-43210",
    address: {
        city: "Mumbai",
        pincode: "400001"
    }
})

// SQL Equivalent:
// INSERT INTO Customers (name, email, phone, city, pincode)
// VALUES ('Rahul Sharma', 'rahul@email.com', '+91-98765-43210', 'Mumbai', '400001')
```

### Insert Many Documents

```javascript
// MongoDB
db.customers.insertMany([
    { name: "Priya", email: "priya@email.com" },
    { name: "Amit", email: "amit@email.com" },
    { name: "Sneha", email: "sneha@email.com" }
])

// SQL Equivalent:
// INSERT INTO Customers (name, email) VALUES
// ('Priya', 'priya@email.com'),
// ('Amit', 'amit@email.com'),
// ('Sneha', 'sneha@email.com')
```

### C# Example
```csharp
// Insert one
var customer = new Customer { Name = "Rahul", Email = "rahul@email.com" };
await _customers.InsertOneAsync(customer);

// Insert many
var customers = new List<Customer> { customer1, customer2 };
await _customers.InsertManyAsync(customers);
```

---

## 🔍 READ Operations

### Find All Documents

```javascript
// MongoDB
db.customers.find()

// SQL: SELECT * FROM Customers
```

### Find with Filter

```javascript
// MongoDB - Equality
db.customers.find({ name: "Rahul" })

// SQL: SELECT * FROM Customers WHERE name = 'Rahul'
```

### Query Operators

| Operator | Description | Example |
|----------|-------------|---------|
| `$eq` | Equal | `{ age: { $eq: 25 } }` |
| `$ne` | Not equal | `{ status: { $ne: "cancelled" } }` |
| `$gt` | Greater than | `{ price: { $gt: 1000 } }` |
| `$gte` | Greater than or equal | `{ age: { $gte: 18 } }` |
| `$lt` | Less than | `{ stock: { $lt: 10 } }` |
| `$lte` | Less than or equal | `{ price: { $lte: 500 } }` |
| `$in` | In array | `{ status: { $in: ["pending", "confirmed"] } }` |
| `$nin` | Not in array | `{ category: { $nin: ["books"] } }` |

### Examples with Operators

```javascript
// Greater than
db.orders.find({ totalAmount: { $gt: 10000 } })
// SQL: SELECT * FROM Orders WHERE totalAmount > 10000

// IN operator
db.orders.find({ status: { $in: ["Pending", "Confirmed"] } })
// SQL: SELECT * FROM Orders WHERE status IN ('Pending', 'Confirmed')

// Multiple conditions (AND)
db.orders.find({
    status: "Delivered",
    totalAmount: { $gte: 5000 }
})
// SQL: SELECT * FROM Orders WHERE status = 'Delivered' AND totalAmount >= 5000

// OR condition
db.orders.find({
    $or: [
        { status: "Pending" },
        { totalAmount: { $gt: 50000 } }
    ]
})
// SQL: SELECT * FROM Orders WHERE status = 'Pending' OR totalAmount > 50000
```

### Query Nested Documents

```javascript
// Query embedded field using dot notation
db.customers.find({ "address.city": "Mumbai" })

// SQL: Would require JOIN with Address table
```

### Projection (Select Specific Fields)

```javascript
// Only return name and email
db.customers.find({}, { name: 1, email: 1 })

// Exclude _id
db.customers.find({}, { name: 1, email: 1, _id: 0 })

// SQL: SELECT name, email FROM Customers
```

### Sorting, Limit, Skip

```javascript
// Sort by name ascending
db.customers.find().sort({ name: 1 })

// Sort by createdAt descending
db.customers.find().sort({ createdAt: -1 })

// Limit results
db.customers.find().limit(10)

// Skip for pagination
db.customers.find().skip(20).limit(10)  // Page 3

// SQL: SELECT * FROM Customers ORDER BY name OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY
```

### C# Examples
```csharp
// Find with filter
var filter = Builders<Customer>.Filter.Eq(c => c.Name, "Rahul");
var customer = await _customers.Find(filter).FirstOrDefaultAsync();

// Greater than
var filter = Builders<Order>.Filter.Gt(o => o.TotalAmount, 10000);
var orders = await _orders.Find(filter).ToListAsync();

// Nested field
var filter = Builders<Customer>.Filter.Eq("address.city", "Mumbai");

// Multiple conditions
var filter = Builders<Order>.Filter.And(
    Builders<Order>.Filter.Eq(o => o.Status, OrderStatus.Pending),
    Builders<Order>.Filter.Gte(o => o.TotalAmount, 5000)
);
```

---

## ✏️ UPDATE Operations

### Update One Document

```javascript
// Replace single field
db.customers.updateOne(
    { email: "rahul@email.com" },  // filter
    { $set: { phone: "+91-99999-99999" } }  // update
)

// SQL: UPDATE Customers SET phone = '+91-99999-99999' WHERE email = 'rahul@email.com'
```

### Update Operators

| Operator | Description | Example |
|----------|-------------|---------|
| `$set` | Set field value | `{ $set: { name: "New Name" } }` |
| `$unset` | Remove field | `{ $unset: { phone: "" } }` |
| `$inc` | Increment value | `{ $inc: { stock: -1 } }` |
| `$min` | Update if new value is less | `{ $min: { lowScore: 50 } }` |
| `$max` | Update if new value is greater | `{ $max: { highScore: 100 } }` |
| `$mul` | Multiply value | `{ $mul: { price: 1.1 } }` |
| `$rename` | Rename field | `{ $rename: { "old": "new" } }` |
| `$push` | Add to array | `{ $push: { tags: "new" } }` |
| `$pull` | Remove from array | `{ $pull: { tags: "old" } }` |
| `$addToSet` | Add to array (no duplicates) | `{ $addToSet: { tags: "unique" } }` |

### Examples

```javascript
// Increment stock
db.products.updateOne(
    { sku: "ELEC-001" },
    { $inc: { stock: -1 } }  // Decrease by 1
)

// Update multiple fields
db.customers.updateOne(
    { _id: ObjectId("...") },
    {
        $set: {
            phone: "new-phone",
            "address.city": "New City"
        }
    }
)

// Add item to array
db.orders.updateOne(
    { orderNumber: "ORD-001" },
    {
        $push: {
            items: {
                productId: ObjectId("..."),
                name: "New Item",
                quantity: 1,
                price: 500
            }
        }
    }
)
```

### Update Many

```javascript
// Update all pending orders older than 30 days to cancelled
db.orders.updateMany(
    {
        status: "Pending",
        createdAt: { $lt: new Date(Date.now() - 30*24*60*60*1000) }
    },
    { $set: { status: "Cancelled" } }
)

// SQL: UPDATE Orders SET status = 'Cancelled' 
//      WHERE status = 'Pending' AND createdAt < DATEADD(day, -30, GETDATE())
```

### C# Examples
```csharp
// Update one field
var filter = Builders<Customer>.Filter.Eq(c => c.Id, customerId);
var update = Builders<Customer>.Update.Set(c => c.Phone, newPhone);
await _customers.UpdateOneAsync(filter, update);

// Multiple updates
var update = Builders<Customer>.Update
    .Set(c => c.Phone, newPhone)
    .Set(c => c.Address.City, newCity);

// Increment
var update = Builders<Product>.Update.Inc(p => p.Stock, -1);

// Push to array
var update = Builders<Order>.Update.Push(o => o.Items, newItem);
```

---

## 🗑️ DELETE Operations

### Delete One

```javascript
db.customers.deleteOne({ email: "test@email.com" })

// SQL: DELETE FROM Customers WHERE email = 'test@email.com'
```

### Delete Many

```javascript
// Delete all cancelled orders older than 1 year
db.orders.deleteMany({
    status: "Cancelled",
    createdAt: { $lt: new Date(Date.now() - 365*24*60*60*1000) }
})

// SQL: DELETE FROM Orders WHERE status = 'Cancelled' AND createdAt < DATEADD(year, -1, GETDATE())
```

### Soft Delete (Recommended Pattern)

```javascript
// Instead of deleting, mark as inactive
db.customers.updateOne(
    { _id: ObjectId("...") },
    { $set: { isActive: false, deletedAt: new Date() } }
)

// Always filter by isActive in queries
db.customers.find({ isActive: true })
```

---

## 📊 Summary: SQL to MongoDB

| SQL | MongoDB |
|-----|---------|
| `INSERT INTO` | `insertOne()` / `insertMany()` |
| `SELECT` | `find()` |
| `SELECT WHERE` | `find({ field: value })` |
| `UPDATE SET` | `updateOne()` with `$set` |
| `DELETE` | `deleteOne()` / `deleteMany()` |
| `ORDER BY` | `sort()` |
| `LIMIT` | `limit()` |
| `OFFSET` | `skip()` |
| `COUNT(*)` | `countDocuments()` |
| `DISTINCT` | `distinct()` |

---

## 🧠 Practice Questions

### Exercise 1: Find All Completed Orders
Write a query to find all orders with status "Delivered".

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({ status: "Delivered" })
```
</details>

---

### Exercise 2: Find High-Value Orders
Find all orders with totalAmount greater than ₹10,000.

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.find({ totalAmount: { $gt: 10000 } })
```
</details>

---

### Exercise 3: Update Multiple Orders
Update all "Pending" orders to "Confirmed".

<details>
<summary>✅ Solution</summary>

```javascript
db.orders.updateMany(
    { status: "Pending" },
    { $set: { status: "Confirmed", updatedAt: new Date() } }
)
```
</details>

---

### Exercise 4: Delete Old Orders
Delete all cancelled orders older than 1 year.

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

## ➡️ Next Steps

Continue to [03_indexing.md](03_indexing.md) to learn about indexes and performance.

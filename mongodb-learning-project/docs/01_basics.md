# Module 1: MongoDB Basics

## 🎯 What You'll Learn
- What is MongoDB and why use it
- BSON vs JSON
- Database, Collection, Document hierarchy
- ObjectId structure
- Basic mongosh commands

---

## 📖 What is MongoDB?

MongoDB is a **NoSQL document database** that stores data in flexible, JSON-like documents called BSON (Binary JSON).

### SQL vs MongoDB Terminology

| SQL | MongoDB | Description |
|-----|---------|-------------|
| Database | Database | Container for collections |
| Table | Collection | Group of documents |
| Row | Document | Single data record |
| Column | Field | Data attribute |
| Primary Key | _id | Unique identifier |
| JOIN | $lookup / Embed | Relating data |

### Why MongoDB?

| Feature | Benefit |
|---------|---------|
| Flexible Schema | Add fields without migrations |
| Horizontal Scaling | Shard across servers |
| Rich Queries | Complex queries, full-text search |
| Embedded Documents | Related data in single document |
| High Performance | Optimized for read/write operations |

---

## 📦 BSON vs JSON

MongoDB stores data in **BSON** (Binary JSON), not plain JSON.

```javascript
// JSON (text)
{
  "name": "Rahul",
  "age": 30
}

// BSON (binary) - same data but:
// ✓ Supports more data types (Date, ObjectId, Binary, etc.)
// ✓ Faster to parse
// ✓ Type information preserved
```

### Additional BSON Types

| Type | Example | Use Case |
|------|---------|----------|
| ObjectId | `ObjectId("507f1f77bcf86cd799439011")` | Unique IDs |
| Date | `ISODate("2024-01-15")` | Timestamps |
| Decimal128 | `NumberDecimal("99.99")` | Financial data |
| Binary | `BinData(0, "base64...")` | Files, images |
| Regex | `/pattern/i` | Pattern matching |

---

## 🔑 ObjectId Explained

Every document has a unique `_id` field. By default, MongoDB uses **ObjectId**.

```
ObjectId("507f1f77bcf86cd799439011")
         ^^^^^^^^ ^^^^^^ ^^^^^^
         │        │      │
         │        │      └── Counter (3 bytes) - unique per process
         │        └────────── Random value (5 bytes) - unique per machine
         └─────────────────── Timestamp (4 bytes) - seconds since epoch
```

### ObjectId Benefits
- **Globally unique** - no coordination needed
- **Time-sortable** - extract creation time
- **12 bytes** - compact and efficient

```javascript
// Extract timestamp from ObjectId
const id = ObjectId("507f1f77bcf86cd799439011");
id.getTimestamp();  // Returns: ISODate("2012-10-17T20:46:22Z")
```

---

## 🔧 Basic mongosh Commands

### Connect to MongoDB
```bash
# Connect to local MongoDB
mongosh

# Connect to specific database
mongosh mongodb://localhost:27017/OrderManagementDB
```

### Database Commands
```javascript
// Show all databases
show dbs

// Switch to database (creates if not exists)
use OrderManagementDB

// Show current database
db

// Drop database
db.dropDatabase()
```

### Collection Commands
```javascript
// Show all collections
show collections

// Create collection explicitly (optional)
db.createCollection("customers")

// Drop collection
db.customers.drop()

// Get collection stats
db.customers.stats()
```

### Document Commands
```javascript
// Insert one document
db.customers.insertOne({
    name: "Rahul Sharma",
    email: "rahul@email.com"
})

// Insert many documents
db.customers.insertMany([
    { name: "Priya", email: "priya@email.com" },
    { name: "Amit", email: "amit@email.com" }
])

// Find all documents
db.customers.find()

// Find with pretty print
db.customers.find().pretty()

// Count documents
db.customers.countDocuments()
```

---

## 🆚 SQL to MongoDB Query Mapping

| SQL | MongoDB |
|-----|---------|
| `SELECT * FROM customers` | `db.customers.find()` |
| `SELECT name, email FROM customers` | `db.customers.find({}, {name: 1, email: 1})` |
| `SELECT * FROM customers WHERE city = 'Mumbai'` | `db.customers.find({city: "Mumbai"})` |
| `SELECT * FROM customers LIMIT 10` | `db.customers.find().limit(10)` |
| `SELECT COUNT(*) FROM customers` | `db.customers.countDocuments()` |

---

## 🧠 Practice Questions

### Exercise 1: Database Creation
Create a database called `practiceDB` and switch to it.

<details>
<summary>💡 Hint</summary>
Use the `use` command to switch to a database.
</details>

<details>
<summary>✅ Solution</summary>

```javascript
use practiceDB
```
</details>

---

### Exercise 2: Insert Documents
Insert 3 sample documents into a `students` collection with fields: `name`, `age`, `grade`.

<details>
<summary>💡 Hint</summary>
Use `insertMany()` for multiple documents.
</details>

<details>
<summary>✅ Solution</summary>

```javascript
db.students.insertMany([
    { name: "Alice", age: 20, grade: "A" },
    { name: "Bob", age: 22, grade: "B" },
    { name: "Charlie", age: 21, grade: "A" }
])
```
</details>

---

### Exercise 3: ObjectId Analysis
Given an ObjectId `"65a1b2c3d4e5f67890123456"`, what can you determine about when this document was created?

<details>
<summary>💡 Hint</summary>
The first 4 bytes (8 hex characters) represent the Unix timestamp.
</details>

<details>
<summary>✅ Solution</summary>

```javascript
// First 8 chars: 65a1b2c3
// Convert to decimal: 1705050819
// This is Unix timestamp

ObjectId("65a1b2c3d4e5f67890123456").getTimestamp()
// Result: ISODate("2024-01-12T10:33:39Z")
```
</details>

---

### Exercise 4: Drop and Recreate
Drop the `students` collection and recreate it with schema validation.

<details>
<summary>💡 Hint</summary>
Use `drop()` and `createCollection()` with validator option.
</details>

<details>
<summary>✅ Solution</summary>

```javascript
// Drop collection
db.students.drop()

// Recreate with validation
db.createCollection("students", {
    validator: {
        $jsonSchema: {
            bsonType: "object",
            required: ["name", "age"],
            properties: {
                name: { bsonType: "string" },
                age: { bsonType: "int", minimum: 0 }
            }
        }
    }
})
```
</details>

---

## 📝 Key Takeaways

1. **MongoDB stores documents** (JSON-like) instead of rows
2. **Collections are schema-less** - documents can have different fields
3. **ObjectId is auto-generated** - unique, sortable, contains timestamp
4. **BSON extends JSON** with additional data types
5. **mongosh is the shell** - used for database administration

---

## ➡️ Next Steps

Continue to [02_crud.md](02_crud.md) to learn CRUD operations in depth.

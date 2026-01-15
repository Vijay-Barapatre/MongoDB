# Module 9: Common Mistakes

## 🎯 Pitfalls to Avoid

---

## ❌ Schema Design Mistakes

### 1. Unbounded Arrays
```javascript
// BAD - Array grows forever
{ userId: "...", logs: [/* thousands of entries */] }

// GOOD - Separate collection
// logs collection with userId reference
```

### 2. Not Using Indexes
```javascript
// BAD - Slow without index
db.orders.find({ status: "Pending" })  // COLLSCAN

// GOOD - Create index first
db.orders.createIndex({ status: 1 })
```

### 3. Wrong Compound Index Order
```javascript
// Index: { status: 1, createdAt: -1 }

// BAD - Can't use index
db.orders.find({ createdAt: { $gt: date } })

// GOOD - Query matches index prefix
db.orders.find({ status: "Pending", createdAt: { $gt: date } })
```

---

## ❌ Query Mistakes

### 4. Forgetting Projection
```javascript
// BAD - Returns all fields
db.orders.find({ status: "Pending" })

// GOOD - Only needed fields
db.orders.find({ status: "Pending" }, { orderNumber: 1, totalAmount: 1 })
```

### 5. Over-using $lookup
```javascript
// BAD - $lookup on every read
db.orders.aggregate([{ $lookup: ... }])

// GOOD - Denormalize frequently accessed data
{ customerId: ObjectId("..."), customerName: "Rahul" }
```

### 6. Not Using Pagination
```javascript
// BAD - Returns all documents
db.orders.find()

// GOOD - Paginate results
db.orders.find().skip(0).limit(20)
```

---

## ❌ Update Mistakes

### 7. Replace vs Update
```javascript
// BAD - Replaces entire document!
db.customers.replaceOne({ _id: id }, { name: "New Name" })

// GOOD - Updates only specified field
db.customers.updateOne({ _id: id }, { $set: { name: "New Name" } })
```

### 8. Forgetting $set
```javascript
// BAD - ERROR! Missing operator
db.customers.updateOne({ _id: id }, { name: "New" })

// GOOD - Use $set operator
db.customers.updateOne({ _id: id }, { $set: { name: "New" } })
```

---

## ❌ Transaction Mistakes

### 9. Long-Running Transactions
```javascript
// BAD - Holds locks too long
session.startTransaction();
// ... many operations ...
await sleep(5000);  // Don't do this!
session.commitTransaction();

// GOOD - Keep transactions short
```

### 10. Transactions on Standalone
```javascript
// BAD - Transactions require replica set
// Will fail on standalone mongod

// GOOD - Run as replica set (even single node)
// mongod --replSet rs0
```

---

## 💡 Best Practices Summary

| Do ✅ | Don't ❌ |
|-------|---------|
| Use indexes | Collection scan |
| Paginate results | Return all docs |
| Use $set for updates | Replace documents |
| Embed bounded arrays | Unbounded arrays |
| Denormalize for reads | $lookup everywhere |
| Keep transactions short | Long-running txns |
| Monitor with explain() | Guess performance |

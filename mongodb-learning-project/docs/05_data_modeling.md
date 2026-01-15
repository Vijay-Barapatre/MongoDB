# Module 5: Data Modeling

## 🎯 What You'll Learn
- Embedding vs Referencing patterns
- One-to-Many relationships
- Schema versioning
- Denormalization strategies

---

## ⚖️ Embed vs Reference

### When to Embed ✅
- Data accessed together
- One-to-one or one-to-few
- Data doesn't change often

### When to Reference ✅
- Data accessed independently  
- Many-to-many
- Unbounded arrays

---

## 📊 Our Schema Design

```javascript
// ORDER - Embeds items, References customer
{
    orderNumber: "ORD-001",
    customerId: ObjectId("..."),    // Reference
    customerName: "Rahul Sharma",   // Denormalized
    items: [{                       // Embedded
        productId: ObjectId("..."),
        name: "Laptop",
        price: 75000,
        quantity: 1
    }]
}
```

| Decision | Reason |
|----------|--------|
| Embed items | Always accessed with order |
| Reference customer | Exists independently |
| Denormalize name | Avoid $lookup |
| Snapshot price | Historical accuracy |

---

## 🔴 Anti-Patterns

1. **Unbounded arrays** - Use separate collection
2. **Deep nesting** - Keep flat
3. **Massive documents** - 16MB limit

---

## ➡️ Next: [06_transactions.md](06_transactions.md)

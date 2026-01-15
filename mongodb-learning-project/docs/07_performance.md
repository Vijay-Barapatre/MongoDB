# Module 7: Performance Optimization

## 🎯 What You'll Learn
- explain() analysis
- Pagination strategies
- Document size limits
- Query optimization

---

## 🔍 Using explain()

```javascript
// Check query execution
db.orders.find({ status: "Pending" }).explain("executionStats")
```

### Key Metrics

| Metric | Good | Bad |
|--------|------|-----|
| Stage | IXSCAN | COLLSCAN |
| docsExamined | ≈ nReturned | >> nReturned |
| executionTimeMillis | Low | High |

---

## 📄 Pagination Strategies

### Offset Pagination (Simple)

```javascript
// Page 3, 10 items per page
db.orders.find().skip(20).limit(10)
```
⚠️ **Problem**: Performance degrades with large offsets

### Cursor Pagination (Efficient)

```javascript
// First page
db.orders.find().sort({ _id: 1 }).limit(10)

// Next page - use last _id
db.orders.find({ _id: { $gt: lastId } }).sort({ _id: 1 }).limit(10)
```
✅ **Better**: Consistent performance

---

## 📏 Document Size Limits

- **Max document**: 16MB
- **Recommended**: Keep under 1MB
- **Large files**: Use GridFS

---

## ⚡ Optimization Checklist

1. ✅ Index fields in WHERE/ORDER BY
2. ✅ Use compound indexes correctly
3. ✅ Project only needed fields
4. ✅ Use cursor pagination
5. ✅ Monitor with explain()
6. ✅ Avoid unbounded arrays

---

## ➡️ Next: [08_practice_questions.md](08_practice_questions.md)

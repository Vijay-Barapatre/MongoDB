// ═══════════════════════════════════════════════════════════════════════════════
// MongoDB Complete Operator Reference
// ═══════════════════════════════════════════════════════════════════════════════
// This is a comprehensive reference for ALL MongoDB operators
// Run: mongosh mongodb://localhost:27017/OrderManagementDB < advanced_reference.js
// ═══════════════════════════════════════════════════════════════════════════════

use OrderManagementDB

print("\n═══════════════════════════════════════════════════════════════════════════════");
print("                    MONGODB COMPLETE OPERATOR REFERENCE                         ");
print("═══════════════════════════════════════════════════════════════════════════════\n");

// ═══════════════════════════════════════════════════════════════════════════════
// SECTION 1: QUERY OPERATORS
// ═══════════════════════════════════════════════════════════════════════════════

print("╔══════════════════════════════════════════════════════════════════════════╗");
print("║                        QUERY OPERATORS REFERENCE                          ║");
print("╚══════════════════════════════════════════════════════════════════════════╝\n");

// Comparison Operators
print("── COMPARISON OPERATORS ──\n");

print("$eq  - Equal");
print("  db.customers.find({ name: { $eq: 'Rahul' } })");
print("  SQL: WHERE name = 'Rahul'\n");

print("$ne  - Not Equal");
print("  db.orders.find({ status: { $ne: 'Cancelled' } })");
print("  SQL: WHERE status <> 'Cancelled'\n");

print("$gt  - Greater Than");
print("  db.orders.find({ totalAmount: { $gt: 10000 } })");
print("  SQL: WHERE totalAmount > 10000\n");

print("$gte - Greater Than or Equal");
print("  db.products.find({ stock: { $gte: 100 } })");
print("  SQL: WHERE stock >= 100\n");

print("$lt  - Less Than");
print("  db.products.find({ price: { $lt: 500 } })");
print("  SQL: WHERE price < 500\n");

print("$lte - Less Than or Equal");
print("  db.orders.find({ totalAmount: { $lte: 5000 } })");
print("  SQL: WHERE totalAmount <= 5000\n");

print("$in  - Matches any value in array");
print("  db.orders.find({ status: { $in: ['Pending', 'Confirmed'] } })");
print("  SQL: WHERE status IN ('Pending', 'Confirmed')\n");

print("$nin - Not in array");
print("  db.orders.find({ status: { $nin: ['Cancelled', 'Refunded'] } })");
print("  SQL: WHERE status NOT IN ('Cancelled', 'Refunded')\n");

// Logical Operators
print("── LOGICAL OPERATORS ──\n");

print("$and - Logical AND");
print("  db.orders.find({ $and: [ { status: 'Delivered' }, { totalAmount: { $gt: 5000 } } ] })");
print("  SQL: WHERE status = 'Delivered' AND totalAmount > 5000\n");

print("$or  - Logical OR");
print("  db.orders.find({ $or: [ { status: 'Pending' }, { status: 'Confirmed' } ] })");
print("  SQL: WHERE status = 'Pending' OR status = 'Confirmed'\n");

print("$not - Logical NOT");
print("  db.products.find({ price: { $not: { $gt: 1000 } } })");
print("  SQL: WHERE NOT (price > 1000)\n");

print("$nor - Logical NOR (neither condition)");
print("  db.orders.find({ $nor: [ { status: 'Cancelled' }, { status: 'Refunded' } ] })");
print("  SQL: WHERE NOT (status = 'Cancelled' OR status = 'Refunded')\n");

// Element Operators
print("── ELEMENT OPERATORS ──\n");

print("$exists - Field exists");
print("  db.customers.find({ phone: { $exists: true } })");
print("  SQL: WHERE phone IS NOT NULL (but checks field existence, not just null)\n");

print("$type - Field is of specified BSON type");
print("  db.products.find({ price: { $type: 'decimal' } })");
print("  SQL: No equivalent (SQL is strictly typed)\n");

// Array Operators
print("── ARRAY QUERY OPERATORS ──\n");

print("$all - Array contains ALL specified elements");
print("  db.products.find({ tags: { $all: ['electronics', 'portable'] } })");
print("  SQL: Would require complex subquery\n");

print("$size - Array has exact size");
print("  db.products.find({ tags: { $size: 3 } })");
print("  SQL: Would require COUNT in subquery\n");

print("$elemMatch - Array element matches multiple conditions");
print("  db.orders.find({ items: { $elemMatch: { quantity: { $gt: 2 }, price: { $lt: 500 } } } })");
print("  SQL: Complex JOIN with multiple conditions\n");

// Text Search Operators
print("── TEXT SEARCH ──\n");

print("$text - Full text search (requires text index)");
print("  db.products.find({ $text: { $search: 'laptop wireless' } })");
print("  SQL: LIKE '%laptop%' or FULLTEXT search\n");

print("$regex - Regular expression match");
print("  db.customers.find({ email: { $regex: /@gmail\\.com$/i } })");
print("  SQL: WHERE email LIKE '%@gmail.com'\n");


// ═══════════════════════════════════════════════════════════════════════════════
// SECTION 2: UPDATE OPERATORS
// ═══════════════════════════════════════════════════════════════════════════════

print("\n╔══════════════════════════════════════════════════════════════════════════╗");
print("║                        UPDATE OPERATORS REFERENCE                          ║");
print("╚══════════════════════════════════════════════════════════════════════════╝\n");

// Field Update Operators
print("── FIELD UPDATE OPERATORS ──\n");

print("$set - Set field value");
print("  db.customers.updateOne({ _id: id }, { $set: { name: 'New Name' } })");
print("  SQL: UPDATE SET name = 'New Name'\n");

print("$unset - Remove field from document");
print("  db.customers.updateOne({ _id: id }, { $unset: { phone: '' } })");
print("  SQL: No direct equivalent (removes field entirely)\n");

print("$inc - Increment numeric value");
print("  db.products.updateOne({ sku: 'P001' }, { $inc: { stock: -1 } })");
print("  SQL: UPDATE SET stock = stock - 1\n");

print("$mul - Multiply numeric value");
print("  db.products.updateOne({ sku: 'P001' }, { $mul: { price: 1.1 } })");
print("  SQL: UPDATE SET price = price * 1.1\n");

print("$min - Update if new value is LESS");
print("  db.products.updateOne({ _id: id }, { $min: { lowestPrice: 100 } })");
print("  SQL: UPDATE SET lowestPrice = LEAST(lowestPrice, 100)\n");

print("$max - Update if new value is GREATER");
print("  db.products.updateOne({ _id: id }, { $max: { highestPrice: 500 } })");
print("  SQL: UPDATE SET highestPrice = GREATEST(highestPrice, 500)\n");

print("$rename - Rename field");
print("  db.customers.updateOne({ _id: id }, { $rename: { 'oldName': 'newName' } })");
print("  SQL: ALTER TABLE RENAME COLUMN (but per-document)\n");

print("$currentDate - Set to current date/time");
print("  db.orders.updateOne({ _id: id }, { $currentDate: { updatedAt: true } })");
print("  SQL: UPDATE SET updatedAt = GETDATE()\n");

print("$setOnInsert - Set only during insert (upsert)");
print("  db.products.updateOne({ sku: 'NEW' }, { $setOnInsert: { createdAt: new Date() } }, { upsert: true })");
print("  SQL: No direct equivalent\n");

// Array Update Operators
print("── ARRAY UPDATE OPERATORS ──\n");

print("$push - Add element to array");
print("  db.products.updateOne({ _id: id }, { $push: { tags: 'new-tag' } })");
print("  SQL: INSERT INTO Tags (productId, tag) VALUES (...)\n");

print("$addToSet - Add to array (only if unique)");
print("  db.products.updateOne({ _id: id }, { $addToSet: { tags: 'unique-tag' } })");
print("  SQL: INSERT WHERE NOT EXISTS (no duplicates)\n");

print("$pop - Remove first (-1) or last (1) array element");
print("  db.products.updateOne({ _id: id }, { $pop: { tags: 1 } })  // Remove last");
print("  SQL: No direct equivalent\n");

print("$pull - Remove matching array elements");
print("  db.products.updateOne({ _id: id }, { $pull: { tags: 'remove-me' } })");
print("  SQL: DELETE FROM Tags WHERE tag = 'remove-me'\n");

print("$pullAll - Remove all matching values");
print("  db.products.updateOne({ _id: id }, { $pullAll: { tags: ['tag1', 'tag2'] } })");
print("  SQL: DELETE FROM Tags WHERE tag IN ('tag1', 'tag2')\n");

print("$ (positional) - Update first matched array element");
print("  db.orders.updateOne({ _id: id, 'items.productId': 'P001' }, { $set: { 'items.$.quantity': 5 } })");
print("  SQL: UPDATE OrderItems SET quantity = 5 WHERE ...\n");

print("$[] (all positional) - Update ALL array elements");
print("  db.orders.updateOne({ _id: id }, { $inc: { 'items.$[].quantity': 1 } })");
print("  SQL: UPDATE all matching rows\n");

print("$[filter] (filtered positional) - Update array elements matching filter");
print("  db.orders.updateOne(");
print("    { _id: id },");
print("    { $set: { 'items.$[elem].shipped': true } },");
print("    { arrayFilters: [{ 'elem.productId': 'P001' }] }");
print("  )");
print("  SQL: Complex conditional update\n");


// ═══════════════════════════════════════════════════════════════════════════════
// SECTION 3: AGGREGATION STAGES
// ═══════════════════════════════════════════════════════════════════════════════

print("\n╔══════════════════════════════════════════════════════════════════════════╗");
print("║                     AGGREGATION STAGES REFERENCE                          ║");
print("╚══════════════════════════════════════════════════════════════════════════╝\n");

print("$match - Filter documents (like WHERE)");
print("  { $match: { status: 'Delivered' } }\n");

print("$group - Group and aggregate (like GROUP BY)");
print("  { $group: { _id: '$status', total: { $sum: '$amount' } } }\n");

print("$project - Shape output (like SELECT)");
print("  { $project: { orderNumber: 1, total: 1, _id: 0 } }\n");

print("$sort - Sort results (like ORDER BY)");
print("  { $sort: { createdAt: -1 } }  // -1 = descending\n");

print("$limit - Limit results (like LIMIT)");
print("  { $limit: 10 }\n");

print("$skip - Skip results (like OFFSET)");
print("  { $skip: 20 }\n");

print("$lookup - Join collections (like JOIN)");
print("  { $lookup: { from: 'customers', localField: 'customerId', foreignField: '_id', as: 'customer' } }\n");

print("$unwind - Flatten arrays");
print("  { $unwind: '$items' }\n");

print("$count - Count documents");
print("  { $count: 'totalOrders' }\n");

print("$addFields - Add new computed fields");
print("  { $addFields: { itemCount: { $size: '$items' } } }\n");

print("$facet - Multiple pipelines in parallel");
print("  { $facet: { summary: [...], details: [...] } }\n");

print("$bucket - Group into ranges");
print("  { $bucket: { groupBy: '$price', boundaries: [0, 100, 500, 1000], default: 'Other' } }\n");

print("$out - Write results to collection");
print("  { $out: 'monthly_reports' }\n");

print("$merge - Merge results into collection");
print("  { $merge: { into: 'summary', on: '_id', whenMatched: 'replace' } }\n");


// ═══════════════════════════════════════════════════════════════════════════════
// SECTION 4: AGGREGATION OPERATORS
// ═══════════════════════════════════════════════════════════════════════════════

print("\n╔══════════════════════════════════════════════════════════════════════════╗");
print("║                   AGGREGATION OPERATORS REFERENCE                          ║");
print("╚══════════════════════════════════════════════════════════════════════════╝\n");

print("── ACCUMULATORS (use in $group) ──\n");
print("$sum    - Sum values: { $sum: '$amount' }");
print("$avg    - Average: { $avg: '$rating' }");
print("$min    - Minimum: { $min: '$price' }");
print("$max    - Maximum: { $max: '$price' }");
print("$first  - First value in group: { $first: '$name' }");
print("$last   - Last value in group: { $last: '$date' }");
print("$push   - Collect into array: { $push: '$item' }");
print("$addToSet - Collect unique values: { $addToSet: '$category' }");
print("$count  - Count documents: { $count: {} }\n");

print("── DATE OPERATORS ──\n");
print("$year   - Extract year: { $year: '$createdAt' }");
print("$month  - Extract month: { $month: '$createdAt' }");
print("$dayOfMonth - Day of month: { $dayOfMonth: '$createdAt' }");
print("$dayOfWeek  - Day of week (1=Sunday): { $dayOfWeek: '$createdAt' }");
print("$hour   - Extract hour: { $hour: '$createdAt' }");
print("$dateToString - Format date: { $dateToString: { format: '%Y-%m-%d', date: '$createdAt' } }\n");

print("── ARRAY OPERATORS ──\n");
print("$size       - Array length: { $size: '$items' }");
print("$arrayElemAt - Element at index: { $arrayElemAt: ['$items', 0] }");
print("$filter     - Filter array: { $filter: { input: '$items', as: 'item', cond: { $gt: ['$$item.qty', 2] } } }");
print("$map        - Transform array: { $map: { input: '$items', as: 'item', in: '$$item.name' } }");
print("$reduce     - Reduce array: { $reduce: { input: '$items', initialValue: 0, in: { $add: ['$$value', '$$this.qty'] } } }\n");

print("── STRING OPERATORS ──\n");
print("$concat     - Concatenate: { $concat: ['$firstName', ' ', '$lastName'] }");
print("$toUpper    - Uppercase: { $toUpper: '$name' }");
print("$toLower    - Lowercase: { $toLower: '$email' }");
print("$substr     - Substring: { $substr: ['$sku', 0, 4] }");
print("$trim       - Trim whitespace: { $trim: { input: '$name' } }\n");

print("── CONDITIONAL OPERATORS ──\n");
print("$cond   - If-then-else: { $cond: { if: { $gt: ['$qty', 10] }, then: 'High', else: 'Low' } }");
print("$ifNull - Default value: { $ifNull: ['$notes', 'No notes'] }");
print("$switch - Multiple conditions: { $switch: { branches: [...], default: 'Other' } }\n");


// ═══════════════════════════════════════════════════════════════════════════════
// SECTION 5: WRITE OPERATIONS
// ═══════════════════════════════════════════════════════════════════════════════

print("\n╔══════════════════════════════════════════════════════════════════════════╗");
print("║                      WRITE OPERATIONS REFERENCE                            ║");
print("╚══════════════════════════════════════════════════════════════════════════╝\n");

print("insertOne - Insert single document");
print("  db.customers.insertOne({ name: 'Rahul', email: 'rahul@email.com' })\n");

print("insertMany - Insert multiple documents");
print("  db.customers.insertMany([{ name: 'A' }, { name: 'B' }])\n");

print("updateOne - Update first matching document");
print("  db.customers.updateOne({ email: 'x@y.com' }, { $set: { name: 'New' } })\n");

print("updateMany - Update all matching documents");
print("  db.orders.updateMany({ status: 'Pending' }, { $set: { status: 'Confirmed' } })\n");

print("replaceOne - Replace entire document");
print("  db.customers.replaceOne({ _id: id }, { newDocument })\n");

print("deleteOne - Delete first matching document");
print("  db.customers.deleteOne({ email: 'test@test.com' })\n");

print("deleteMany - Delete all matching documents");
print("  db.orders.deleteMany({ status: 'Cancelled', createdAt: { $lt: cutoffDate } })\n");

print("findOneAndUpdate - Find, update, and return");
print("  db.products.findOneAndUpdate({ sku: 'P001' }, { $inc: { stock: -1 } }, { returnDocument: 'before' })\n");

print("findOneAndDelete - Find, delete, and return");
print("  db.queue.findOneAndDelete({ status: 'pending' })\n");

print("bulkWrite - Multiple operations in one call");
print("  db.products.bulkWrite([");
print("    { insertOne: { document: {...} } },");
print("    { updateOne: { filter: {...}, update: {...} } },");
print("    { deleteOne: { filter: {...} } }");
print("  ])\n");


// ═══════════════════════════════════════════════════════════════════════════════
// SECTION 6: INDEX TYPES
// ═══════════════════════════════════════════════════════════════════════════════

print("\n╔══════════════════════════════════════════════════════════════════════════╗");
print("║                         INDEX TYPES REFERENCE                              ║");
print("╚══════════════════════════════════════════════════════════════════════════╝\n");

print("Single Field Index");
print("  db.customers.createIndex({ email: 1 })\n");

print("Compound Index (order matters!)");
print("  db.orders.createIndex({ status: 1, createdAt: -1 })\n");

print("Unique Index");
print("  db.customers.createIndex({ email: 1 }, { unique: true })\n");

print("Multi-key Index (on arrays)");
print("  db.products.createIndex({ tags: 1 })\n");

print("Text Index (full-text search)");
print("  db.products.createIndex({ name: 'text', description: 'text' })\n");

print("TTL Index (auto-delete after time)");
print("  db.sessions.createIndex({ expiresAt: 1 }, { expireAfterSeconds: 0 })\n");

print("Partial Index (index subset of documents)");
print("  db.orders.createIndex({ status: 1 }, { partialFilterExpression: { status: 'Pending' } })\n");

print("Sparse Index (only index documents with field)");
print("  db.customers.createIndex({ phone: 1 }, { sparse: true })\n");

print("Geospatial Index (2dsphere for geo queries)");
print("  db.stores.createIndex({ location: '2dsphere' })\n");


print("\n═══════════════════════════════════════════════════════════════════════════════");
print("                            REFERENCE COMPLETE                                  ");
print("═══════════════════════════════════════════════════════════════════════════════\n");

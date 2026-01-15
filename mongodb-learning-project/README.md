# MongoDB Learning Project 🎓

## Online Order Management System - Learning Edition

A comprehensive MongoDB learning project designed for developers with SQL background. This project uses **MongoDB Community Edition** with **.NET 8** and covers everything from basics to production-ready patterns.

---

## 🎯 Learning Objectives

After completing this project, you will be able to:

- ✅ **Think in Documents** - Shift from tables to document-oriented design
- ✅ **Design MongoDB Schemas** - Master embedding vs referencing patterns
- ✅ **Write Optimized Queries** - Use indexes and aggregation pipelines
- ✅ **Handle Transactions** - Implement ACID-compliant operations
- ✅ **Pass MongoDB Interviews** - Practice with real interview questions

---

## 🛠️ Prerequisites

### Required Software

| Software | Version | Purpose |
|----------|---------|---------|
| [MongoDB Community Edition](https://www.mongodb.com/try/download/community) | 7.0+ | Database server |
| [MongoDB Compass](https://www.mongodb.com/try/download/compass) | Latest | GUI for MongoDB |
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0+ | Runtime for application |
| mongosh | Included with MongoDB | Command-line shell |

### Installation Verification

```bash
# Check MongoDB is running
mongosh --eval "db.version()"

# Check .NET SDK
dotnet --version

# Should show 8.0.x or higher
```

---

## 🚀 Quick Start

### 1. Clone/Setup the Project

```bash
cd d:\MyPOC\MongoDB\mongodb-learning-project
dotnet restore
dotnet build
```

### 2. Start MongoDB (if not running as service)

```powershell
# Windows: Open Command Prompt as Administrator
net start MongoDB

# Or start manually
mongod --dbpath "C:\data\db"
```

### 3. Seed the Database

```bash
dotnet run --project src/MongoDbLearning.Console -- seed
```

### 4. Connect with MongoDB Compass

- Open MongoDB Compass
- Connect to: `mongodb://localhost:27017`
- Select database: `OrderManagementDB`

---

## 📚 Learning Path

Follow the documentation in this order:

### Phase 1: Foundations
| Doc | Topic | Time |
|-----|-------|------|
| [01_basics.md](docs/01_basics.md) | MongoDB fundamentals, BSON, ObjectId | 30 min |
| [05_data_modeling.md](docs/05_data_modeling.md) | Schema design patterns | 45 min |

### Phase 2: Core Operations
| Doc | Topic | Time |
|-----|-------|------|
| [02_crud.md](docs/02_crud.md) | Insert, Find, Update, Delete | 60 min |
| [03_indexing.md](docs/03_indexing.md) | Index strategies and performance | 45 min |

### Phase 3: Advanced Topics
| Doc | Topic | Time |
|-----|-------|------|
| [04_aggregation.md](docs/04_aggregation.md) | Aggregation framework | 90 min |
| [06_transactions.md](docs/06_transactions.md) | ACID transactions | 30 min |
| [07_performance.md](docs/07_performance.md) | Query optimization | 45 min |

### Phase 4: Mastery
| Doc | Topic | Time |
|-----|-------|------|
| [08_practice_questions.md](docs/08_practice_questions.md) | Interview preparation | 60 min |
| [09_common_mistakes.md](docs/09_common_mistakes.md) | Pitfalls to avoid | 30 min |

---

## 🧪 Practice Exercises

| File | Description | Difficulty |
|------|-------------|------------|
| [crud_tasks.md](practice/crud_tasks.md) | CRUD operation exercises | ⭐⭐ |
| [query_challenges.md](practice/query_challenges.md) | Query problem solving | ⭐⭐⭐ |
| [aggregation_challenges.md](practice/aggregation_challenges.md) | Pipeline challenges | ⭐⭐⭐⭐ |
| [performance_challenges.md](practice/performance_challenges.md) | Optimization tasks | ⭐⭐⭐⭐⭐ |

---

## 📁 Project Structure

```
mongodb-learning-project/
│
├── docs/                              # 📖 Learning documentation
│   ├── 01_basics.md
│   ├── 02_crud.md
│   ├── 03_indexing.md
│   ├── 04_aggregation.md
│   ├── 05_data_modeling.md
│   ├── 06_transactions.md
│   ├── 07_performance.md
│   ├── 08_practice_questions.md
│   └── 09_common_mistakes.md
│
├── practice/                          # ✏️ Hands-on exercises
│   ├── crud_tasks.md
│   ├── query_challenges.md
│   ├── aggregation_challenges.md
│   └── performance_challenges.md
│
├── scripts/                           # 🔧 mongosh scripts (JavaScript)
│   ├── seed_data.js
│   ├── indexes.js
│   └── aggregations.js
│
├── src/                               # 💻 .NET 8 Application
│   ├── MongoDbLearning.Console/       # Console app for examples
│   ├── MongoDbLearning.Core/          # Domain models & interfaces
│   └── MongoDbLearning.Infrastructure/# MongoDB repositories
│
└── README.md
```

---

## 🗄️ Database Schema Overview

### Collections

```
OrderManagementDB
├── customers      # Customer profiles
├── products       # Product catalog
├── orders         # Orders with embedded items
└── audit_logs     # System audit trail (TTL indexed)
```

### Data Model (C# Classes)

```csharp
// Customer (Referenced by Orders)
public class Customer
{
    public ObjectId Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public Address Address { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

// Order (Embeds OrderItems)
public class Order
{
    public ObjectId Id { get; set; }
    public string OrderNumber { get; set; }
    public ObjectId CustomerId { get; set; }      // Reference
    public List<OrderItem> Items { get; set; }    // Embedded
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// Product
public class Product
{
    public ObjectId Id { get; set; }
    public string Sku { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; }
}
```

---

## 🔗 SQL to MongoDB Quick Reference

| SQL Concept | MongoDB Equivalent | .NET Driver |
|-------------|-------------------|-------------|
| Database | Database | IMongoDatabase |
| Table | Collection | IMongoCollection<T> |
| Row | Document | BsonDocument / POCO |
| Column | Field | Property |
| Primary Key | _id (ObjectId) | ObjectId |
| Foreign Key | Reference (ObjectId) | ObjectId |
| JOIN | $lookup / Embedding | Lookup / Navigation |
| GROUP BY | $group | Aggregate().Group() |
| INDEX | Index | CreateIndex() |

---

## 🎓 Technology Stack

- **Database**: MongoDB Community Edition 7.0+
- **GUI**: MongoDB Compass
- **Shell**: mongosh
- **Runtime**: .NET 8
- **Driver**: MongoDB.Driver (Official C# Driver)

---

## 📦 NuGet Packages Used

| Package | Version | Purpose |
|---------|---------|---------|
| MongoDB.Driver | 2.23+ | Official MongoDB driver |
| MongoDB.Bson | 2.23+ | BSON serialization |

---

## 📝 Notes

> **Important**: This project uses MongoDB Community Edition only. No Atlas or paid services required.

> **Tip**: mongosh scripts use JavaScript syntax, while the .NET code uses C# with the MongoDB Driver.

---

**Happy Learning! 🚀**

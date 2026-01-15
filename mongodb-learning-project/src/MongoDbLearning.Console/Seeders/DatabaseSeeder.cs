using MongoDB.Bson;
using MongoDbLearning.Core.Entities;
using MongoDbLearning.Infrastructure.Data;

namespace MongoDbLearning.Console.Seeders;

/// <summary>
/// Database Seeder - Populates the database with sample data.
/// 
/// This class creates realistic sample data for learning purposes:
/// - 10 Customers with various profiles
/// - 20+ Products across different categories
/// - 50+ Orders with embedded items
/// - Audit logs for tracking
/// 
/// Run with: dotnet run --project src/MongoDbLearning.Console -- seed
/// </summary>
public class DatabaseSeeder
{
    private readonly MongoDbContext _context;
    private readonly Random _random = new(42); // Fixed seed for reproducibility

    public DatabaseSeeder(MongoDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Seeds all collections with sample data.
    /// </summary>
    public async Task SeedAllAsync(bool dropExisting = true)
    {
        System.Console.WriteLine("🌱 Starting database seeding...\n");

        if (dropExisting)
        {
            System.Console.WriteLine("🗑️  Dropping existing collections...");
            await _context.DropAllCollectionsAsync();
            System.Console.WriteLine("   ✅ Collections dropped\n");
        }

        // Seed in order (dependencies first)
        var customers = await SeedCustomersAsync();
        var products = await SeedProductsAsync();
        await SeedOrdersAsync(customers, products);
        await SeedAuditLogsAsync();

        System.Console.WriteLine("\n✅ Database seeding completed!");
        System.Console.WriteLine("   Use MongoDB Compass to explore the data.");
    }

    /// <summary>
    /// Seeds customer collection.
    /// </summary>
    private async Task<List<Customer>> SeedCustomersAsync()
    {
        System.Console.WriteLine("👤 Seeding customers...");

        var customers = new List<Customer>
        {
            new Customer
            {
                Name = "Rahul Sharma",
                Email = "rahul.sharma@email.com",
                Phone = "+91-98765-43210",
                Address = new Address
                {
                    Street = "123 MG Road",
                    City = "Mumbai",
                    State = "Maharashtra",
                    Pincode = "400001"
                }
            },
            new Customer
            {
                Name = "Priya Patel",
                Email = "priya.patel@email.com",
                Phone = "+91-98765-43211",
                Address = new Address
                {
                    Street = "456 Brigade Road",
                    City = "Bangalore",
                    State = "Karnataka",
                    Pincode = "560001"
                }
            },
            new Customer
            {
                Name = "Amit Kumar",
                Email = "amit.kumar@email.com",
                Phone = "+91-98765-43212",
                Address = new Address
                {
                    Street = "789 Connaught Place",
                    City = "New Delhi",
                    State = "Delhi",
                    Pincode = "110001"
                }
            },
            new Customer
            {
                Name = "Sneha Reddy",
                Email = "sneha.reddy@email.com",
                Phone = "+91-98765-43213",
                Address = new Address
                {
                    Street = "321 Jubilee Hills",
                    City = "Hyderabad",
                    State = "Telangana",
                    Pincode = "500033"
                }
            },
            new Customer
            {
                Name = "Vikram Singh",
                Email = "vikram.singh@email.com",
                Phone = "+91-98765-43214",
                Address = new Address
                {
                    Street = "654 Salt Lake",
                    City = "Kolkata",
                    State = "West Bengal",
                    Pincode = "700001"
                }
            },
            new Customer
            {
                Name = "Anjali Gupta",
                Email = "anjali.gupta@email.com",
                Phone = "+91-98765-43215",
                Address = new Address
                {
                    Street = "987 Anna Nagar",
                    City = "Chennai",
                    State = "Tamil Nadu",
                    Pincode = "600040"
                }
            },
            new Customer
            {
                Name = "Rohit Verma",
                Email = "rohit.verma@email.com",
                Phone = "+91-98765-43216",
                Address = new Address
                {
                    Street = "147 Baner Road",
                    City = "Pune",
                    State = "Maharashtra",
                    Pincode = "411045"
                }
            },
            new Customer
            {
                Name = "Kavitha Nair",
                Email = "kavitha.nair@email.com",
                Phone = "+91-98765-43217",
                Address = new Address
                {
                    Street = "258 MG Road",
                    City = "Kochi",
                    State = "Kerala",
                    Pincode = "682001"
                }
            },
            new Customer
            {
                Name = "Suresh Menon",
                Email = "suresh.menon@email.com",
                Phone = "+91-98765-43218",
                Address = new Address
                {
                    Street = "369 Ashram Road",
                    City = "Ahmedabad",
                    State = "Gujarat",
                    Pincode = "380001"
                }
            },
            new Customer
            {
                Name = "Deepa Iyer",
                Email = "deepa.iyer@email.com",
                Phone = "+91-98765-43219",
                Address = new Address
                {
                    Street = "741 Park Street",
                    City = "Mumbai",
                    State = "Maharashtra",
                    Pincode = "400002"
                },
                IsActive = false  // Inactive customer for testing
            }
        };

        await _context.Customers.InsertManyAsync(customers);
        System.Console.WriteLine($"   ✅ Inserted {customers.Count} customers");

        return customers;
    }

    /// <summary>
    /// Seeds product collection.
    /// </summary>
    private async Task<List<Product>> SeedProductsAsync()
    {
        System.Console.WriteLine("📦 Seeding products...");

        var products = new List<Product>
        {
            // Electronics
            new Product { Sku = "ELEC-001", Name = "Laptop Pro 15", Category = "Electronics", Price = 75000, Stock = 50, Tags = new List<string> { "laptop", "computer", "work" } },
            new Product { Sku = "ELEC-002", Name = "Smartphone X", Category = "Electronics", Price = 45000, Stock = 100, Tags = new List<string> { "phone", "mobile", "android" } },
            new Product { Sku = "ELEC-003", Name = "Wireless Earbuds", Category = "Electronics", Price = 3500, Stock = 200, Tags = new List<string> { "audio", "bluetooth", "portable" } },
            new Product { Sku = "ELEC-004", Name = "Smart Watch Pro", Category = "Electronics", Price = 15000, Stock = 75, Tags = new List<string> { "wearable", "fitness", "smart" } },
            new Product { Sku = "ELEC-005", Name = "Tablet 10 inch", Category = "Electronics", Price = 25000, Stock = 60, Tags = new List<string> { "tablet", "portable", "entertainment" } },
            
            // Clothing
            new Product { Sku = "CLTH-001", Name = "Cotton T-Shirt", Category = "Clothing", Price = 599, Stock = 500, Tags = new List<string> { "casual", "cotton", "summer" } },
            new Product { Sku = "CLTH-002", Name = "Denim Jeans", Category = "Clothing", Price = 1499, Stock = 300, Tags = new List<string> { "denim", "casual", "everyday" } },
            new Product { Sku = "CLTH-003", Name = "Formal Shirt", Category = "Clothing", Price = 1299, Stock = 250, Tags = new List<string> { "formal", "office", "cotton" } },
            new Product { Sku = "CLTH-004", Name = "Winter Jacket", Category = "Clothing", Price = 3999, Stock = 100, Tags = new List<string> { "winter", "warm", "outdoor" } },
            new Product { Sku = "CLTH-005", Name = "Sports Shoes", Category = "Clothing", Price = 2999, Stock = 150, Tags = new List<string> { "sports", "running", "fitness" } },
            
            // Home & Kitchen
            new Product { Sku = "HOME-001", Name = "Coffee Maker", Category = "Home & Kitchen", Price = 4500, Stock = 80, Tags = new List<string> { "kitchen", "appliance", "coffee" } },
            new Product { Sku = "HOME-002", Name = "Air Purifier", Category = "Home & Kitchen", Price = 12000, Stock = 40, Tags = new List<string> { "health", "air", "home" } },
            new Product { Sku = "HOME-003", Name = "Non-stick Cookware Set", Category = "Home & Kitchen", Price = 3500, Stock = 120, Tags = new List<string> { "kitchen", "cooking", "utensils" } },
            new Product { Sku = "HOME-004", Name = "Vacuum Cleaner", Category = "Home & Kitchen", Price = 8000, Stock = 60, Tags = new List<string> { "cleaning", "home", "appliance" } },
            new Product { Sku = "HOME-005", Name = "Microwave Oven", Category = "Home & Kitchen", Price = 7500, Stock = 45, Tags = new List<string> { "kitchen", "cooking", "appliance" } },
            
            // Books
            new Product { Sku = "BOOK-001", Name = "MongoDB: The Definitive Guide", Category = "Books", Price = 650, Stock = 200, Tags = new List<string> { "technology", "database", "programming" } },
            new Product { Sku = "BOOK-002", Name = "Clean Code", Category = "Books", Price = 550, Stock = 180, Tags = new List<string> { "technology", "programming", "best-practices" } },
            new Product { Sku = "BOOK-003", Name = "System Design Interview", Category = "Books", Price = 750, Stock = 150, Tags = new List<string> { "technology", "interview", "architecture" } },
            new Product { Sku = "BOOK-004", Name = "The Pragmatic Programmer", Category = "Books", Price = 600, Stock = 170, Tags = new List<string> { "technology", "programming", "career" } },
            new Product { Sku = "BOOK-005", Name = "Designing Data-Intensive Applications", Category = "Books", Price = 850, Stock = 100, Tags = new List<string> { "technology", "database", "distributed-systems" } },
            
            // Out of stock product for testing
            new Product { Sku = "ELEC-006", Name = "Gaming Console", Category = "Electronics", Price = 35000, Stock = 0, Tags = new List<string> { "gaming", "entertainment" } },
            
            // Inactive product for testing
            new Product { Sku = "DISC-001", Name = "Discontinued Item", Category = "Misc", Price = 999, Stock = 10, Tags = new List<string> { "clearance" }, IsActive = false }
        };

        await _context.Products.InsertManyAsync(products);
        System.Console.WriteLine($"   ✅ Inserted {products.Count} products");

        return products;
    }

    /// <summary>
    /// Seeds orders with embedded items.
    /// </summary>
    private async Task SeedOrdersAsync(List<Customer> customers, List<Product> products)
    {
        System.Console.WriteLine("🛒 Seeding orders...");

        var activeCustomers = customers.Where(c => c.IsActive).ToList();
        var activeProducts = products.Where(p => p.IsActive && p.Stock > 0).ToList();
        var orders = new List<Order>();
        var statuses = Enum.GetValues<OrderStatus>().Where(s => s != OrderStatus.Refunded).ToArray();

        // Create 50 orders spread across last 90 days
        for (int i = 0; i < 50; i++)
        {
            var customer = activeCustomers[_random.Next(activeCustomers.Count)];
            var orderDate = DateTime.UtcNow.AddDays(-_random.Next(0, 90));
            var status = statuses[_random.Next(statuses.Length)];

            // Create 1-5 order items
            var itemCount = _random.Next(1, 6);
            var selectedProducts = activeProducts
                .OrderBy(_ => _random.Next())
                .Take(itemCount)
                .ToList();

            var items = selectedProducts.Select(p =>
            {
                var qty = _random.Next(1, 4);
                return new OrderItem
                {
                    ProductId = p.Id!,
                    Sku = p.Sku,
                    Name = p.Name,
                    Quantity = qty,
                    Price = p.Price,
                    Subtotal = p.Price * qty
                };
            }).ToList();

            var order = new Order
            {
                OrderNumber = $"ORD-{orderDate:yyyyMMdd}-{(i + 1):D4}",
                CustomerId = customer.Id!,
                CustomerName = customer.Name,
                Items = items,
                TotalAmount = items.Sum(item => item.Subtotal),
                Status = status,
                ShippingAddress = customer.Address,
                CreatedAt = orderDate,
                UpdatedAt = orderDate,
                Notes = i % 5 == 0 ? "Priority delivery requested" : null
            };

            // Set shipped/delivered dates based on status
            if (status == OrderStatus.Shipped || status == OrderStatus.Delivered)
            {
                order.ShippedAt = orderDate.AddDays(1);
            }
            if (status == OrderStatus.Delivered)
            {
                order.DeliveredAt = orderDate.AddDays(3);
            }

            orders.Add(order);
        }

        // Add some specific orders for testing scenarios
        orders.Add(new Order
        {
            OrderNumber = "ORD-HIGH-VALUE-001",
            CustomerId = activeCustomers[0].Id!,
            CustomerName = activeCustomers[0].Name,
            Items = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductId = activeProducts.First(p => p.Category == "Electronics").Id!,
                    Sku = "ELEC-001",
                    Name = "Laptop Pro 15",
                    Quantity = 2,
                    Price = 75000,
                    Subtotal = 150000
                }
            },
            TotalAmount = 150000,
            Status = OrderStatus.Delivered,
            ShippingAddress = activeCustomers[0].Address,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            ShippedAt = DateTime.UtcNow.AddDays(-4),
            DeliveredAt = DateTime.UtcNow.AddDays(-2)
        });

        await _context.Orders.InsertManyAsync(orders);
        System.Console.WriteLine($"   ✅ Inserted {orders.Count} orders");
    }

    /// <summary>
    /// Seeds audit logs collection.
    /// </summary>
    private async Task SeedAuditLogsAsync()
    {
        System.Console.WriteLine("📋 Seeding audit logs...");

        var logs = new List<AuditLog>
        {
            new AuditLog
            {
                Action = AuditAction.Create,
                Collection = "customers",
                PerformedBy = "system",
                Details = new BsonDocument("message", "Initial customer seeding"),
                Timestamp = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            },
            new AuditLog
            {
                Action = AuditAction.Create,
                Collection = "products",
                PerformedBy = "system",
                Details = new BsonDocument("message", "Initial product seeding"),
                Timestamp = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            },
            new AuditLog
            {
                Action = AuditAction.Create,
                Collection = "orders",
                PerformedBy = "system",
                Details = new BsonDocument("message", "Initial order seeding"),
                Timestamp = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            },
            // Add some logs that will expire soon (for TTL testing)
            new AuditLog
            {
                Action = AuditAction.Read,
                Collection = "products",
                PerformedBy = "test-user",
                Details = new BsonDocument("message", "This log expires in 1 minute"),
                Timestamp = DateTime.UtcNow.AddMinutes(-29),
                ExpiresAt = DateTime.UtcNow.AddMinutes(1)  // Expires in 1 minute
            }
        };

        await _context.AuditLogs.InsertManyAsync(logs);
        System.Console.WriteLine($"   ✅ Inserted {logs.Count} audit logs");
    }
}

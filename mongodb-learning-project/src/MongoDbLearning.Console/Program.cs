using MongoDbLearning.Console.Examples;
using MongoDbLearning.Console.Seeders;
using MongoDbLearning.Console.Setup;
using MongoDbLearning.Infrastructure.Data;

// MongoDB Learning Project - Console Application
// ===============================================
// Commands:
//   dotnet run -- seed          : Seed database with sample data
//   dotnet run -- indexes       : Create database indexes
//   dotnet run -- crud          : Run CRUD examples
//   dotnet run -- aggregation   : Run aggregation examples
//   dotnet run -- transactions  : Run transaction examples
//   dotnet run -- advanced      : Run advanced operations examples
//   dotnet run -- all           : Run everything

Console.WriteLine(@"
╔═══════════════════════════════════════════════════════════════╗
║                                                               ║
║   🍃 MongoDB Learning Project                                 ║
║   ─────────────────────────────────────────────────────────   ║
║   Online Order Management System                              ║
║                                                               ║
╚═══════════════════════════════════════════════════════════════╝
");

// Parse command line argument
var command = args.Length > 0 ? args[0].ToLower() : "help";

try
{
    // Connect to MongoDB
    Console.WriteLine("🔌 Connecting to MongoDB...");
    var context = new MongoDbContext();
    
    var isConnected = await context.TestConnectionAsync();
    if (!isConnected)
    {
        Console.WriteLine("❌ Cannot connect to MongoDB!");
        Console.WriteLine("   Make sure MongoDB is running on localhost:27017");
        Console.WriteLine("   Start with: net start MongoDB");
        return 1;
    }
    Console.WriteLine("✅ Connected to MongoDB\n");

    // Execute command
    switch (command)
    {
        case "seed":
            var seeder = new DatabaseSeeder(context);
            await seeder.SeedAllAsync();
            break;

        case "indexes":
            var indexSetup = new IndexSetup(context);
            await indexSetup.CreateAllIndexesAsync();
            break;

        case "crud":
            var crudExamples = new CrudExamples(context);
            await crudExamples.RunAllExamplesAsync();
            break;

        case "aggregation":
            var aggExamples = new AggregationExamples(context);
            await aggExamples.RunAllExamplesAsync();
            break;

        case "transactions":
            var txnExamples = new TransactionExamples(context);
            await txnExamples.RunAllExamplesAsync();
            break;

        case "advanced":
            var advExamples = new AdvancedOperationsExamples(context);
            await advExamples.RunAllExamplesAsync();
            break;

        case "all":
            Console.WriteLine("🚀 Running all examples...\n");
            
            var allSeeder = new DatabaseSeeder(context);
            await allSeeder.SeedAllAsync();
            Console.WriteLine();
            
            var allIndexSetup = new IndexSetup(context);
            await allIndexSetup.CreateAllIndexesAsync();
            Console.WriteLine();
            
            var allCrud = new CrudExamples(context);
            await allCrud.RunAllExamplesAsync();
            Console.WriteLine();
            
            var allAgg = new AggregationExamples(context);
            await allAgg.RunAllExamplesAsync();
            Console.WriteLine();

            var allAdv = new AdvancedOperationsExamples(context);
            await allAdv.RunAllExamplesAsync();
            break;

        case "help":
        default:
            PrintHelp();
            break;
    }

    Console.WriteLine("\n🎉 Done!");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Error: {ex.Message}");
    Console.WriteLine($"\nStack trace:\n{ex.StackTrace}");
    return 1;
}

void PrintHelp()
{
    Console.WriteLine(@"
Usage: dotnet run -- <command>

Commands:
  seed          Seed database with sample data (customers, products, orders)
  indexes       Create database indexes for optimal performance
  crud          Run CRUD operation examples
  aggregation   Run aggregation pipeline examples
  transactions  Run transaction examples
  advanced      Run advanced operations (BulkWrite, FindOneAndUpdate, etc.)
  all           Run seed + indexes + all examples
  help          Show this help message

Examples:
  dotnet run -- seed
  dotnet run -- crud
  dotnet run -- advanced
  dotnet run -- all
");
}


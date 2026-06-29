using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    // These are made static so our menu methods can access them easily.
    static IProductService productService;
    static ILoggerService logger;
    static IValidationService validationService;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // ---------- STEP 1: Build configuration from appsettings.json ----------
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            //.AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        // ---------- STEP 2: Set up the DI container ----------
        var services = new ServiceCollection();

        // Register repository and service as SCOPED
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IValidationService, ValidationService>();

        // Register logger as SINGLETON (one instance for whole app)
        services.AddSingleton<ILoggerService, LoggerService>();

        // Register transaction manager as SCOPED
        services.AddScoped<ITransactionManager, TransactionManager>();

        // Register cache as TRANSIENT (new instance every time)
        services.AddTransient<ICacheService, CacheService>();

        // Bind the "AppSettings" section of appsettings.json to our AppSettings class
        services.Configure<AppSettings>(configuration.GetSection("AppSettings"));

        // Build the actual container that can now CREATE objects for us
        var serviceProvider = services.BuildServiceProvider();

        // ---------- STEP 3: Resolve (fetch) services from the container ----------
        // Notice: we never write "new ProductService()" anywhere ourselves.
        // The container builds it, including its dependencies, automatically.
        productService = serviceProvider.GetService<IProductService>();
        logger = serviceProvider.GetService<ILoggerService>();
        validationService = serviceProvider.GetService<IValidationService>();

        logger.Log("Application starting...");

        // ---------- STEP 4: Demonstrate the 3 service lifetimes ----------
        DemonstrateServiceLifetimes(serviceProvider);

        // ---------- STEP 5: Load hardcoded starting inventory ----------
        productService.AddProduct(new Product(1, "Laptop", 55000, "Electronics", 10));
        productService.AddProduct(new Product(2, "Mouse", 500, "Electronics", 50));
        productService.AddProduct(new Product(3, "Office Chair", 7000, "Furniture", 15));
        productService.AddProduct(new Product(4, "Desk", 12000, "Furniture", 8));
        productService.AddProduct(new Product(5, "Keyboard", 1500, "Electronics", 30));
        productService.AddProduct(new Product(6, "Monitor", 18000, "Electronics", 12));
        productService.AddProduct(new Product(7, "Bookshelf", 4500, "Furniture", 5));

        Console.WriteLine("\nInventory loaded with 7 starting products.\n");

        bool running = true;

        // ---------- Main menu loop ----------
        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAllProducts();
                    break;
                case "2":
                    AddNewProduct();
                    break;
                case "3":
                    ShowPriceWithTaxAndDiscount();
                    break;
                case "4":
                    CheckLowStock();
                    break;
                case "0":
                    running = false;
                    logger.Log("Application exiting.");
                    Console.WriteLine("Exiting. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Try again.\n");
                    break;
            }
        }
    }

    // ---------- Demonstrates Singleton, Scoped, and Transient differences ----------
    static void DemonstrateServiceLifetimes(ServiceProvider serviceProvider)
    {
        Console.WriteLine("\n----- SERVICE LIFETIME DEMO -----");

        // SINGLETON: fetching it twice gives the SAME instance ID both times
        var logger1 = serviceProvider.GetService<ILoggerService>();
        var logger2 = serviceProvider.GetService<ILoggerService>();
        logger1.Log("First fetch of logger");
        logger2.Log("Second fetch of logger (should show SAME instance ID)");

        // TRANSIENT: fetching it twice gives a DIFFERENT instance ID each time
        var cache1 = serviceProvider.GetService<ICacheService>();
        var cache2 = serviceProvider.GetService<ICacheService>();
        cache1.ShowCacheInfo();
        cache2.ShowCacheInfo(); // different instance ID than cache1

        // SCOPED: within the SAME scope, same instance; in a NEW scope, different instance
        using (var scope1 = serviceProvider.CreateScope())
        {
            var tx1a = scope1.ServiceProvider.GetService<ITransactionManager>();
            var tx1b = scope1.ServiceProvider.GetService<ITransactionManager>();
            tx1a.StartTransaction();
            tx1b.StartTransaction(); // SAME instance ID as tx1a (same scope)
        }

        using (var scope2 = serviceProvider.CreateScope())
        {
            var tx2 = scope2.ServiceProvider.GetService<ITransactionManager>();
            tx2.StartTransaction(); // DIFFERENT instance ID (new scope)
        }

        Console.WriteLine("----- END OF LIFETIME DEMO -----\n");
    }

    // ---------- Menu display ----------
    static void ShowMenu()
    {
        Console.WriteLine("===== PRODUCT INVENTORY MENU (Day 2) =====");
        Console.WriteLine("1. View All Products");
        Console.WriteLine("2. Add New Product (with Validation)");
        Console.WriteLine("3. Show Price with Tax & Discount (from config)");
        Console.WriteLine("4. Check Low Stock Products");
        Console.WriteLine("0. Exit");
        Console.Write("Enter your choice: ");
    }

    // ---------- 1. View All Products ----------
    static void ViewAllProducts()
    {
        Console.WriteLine("\n----- ALL PRODUCTS -----");
        List<Product> products = productService.GetAllProducts();

        foreach (Product p in products)
        {
            Console.WriteLine(p);
        }
        Console.WriteLine();
    }

    // ---------- 2. Add New Product, validated using Data Annotations ----------
    static void AddNewProduct()
    {
        Console.WriteLine("\n----- ADD NEW PRODUCT -----");

        Console.Write("Enter Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Price: ");
        double price = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Category: ");
        string category = Console.ReadLine();

        Console.Write("Enter Stock: ");
        int stock = Convert.ToInt32(Console.ReadLine());

        Product newProduct = new Product(id, name, price, category, stock);

        // Validate BEFORE adding - this is where Data Annotations actually get checked
        bool isValid = validationService.ValidateProduct(newProduct, out List<string> errors);

        if (isValid)
        {
            productService.AddProduct(newProduct);
            logger.Log($"Product '{name}' added successfully.");
        }
        else
        {
            Console.WriteLine("Validation failed:");
            foreach (string error in errors)
            {
                Console.WriteLine(" - " + error);
            }
        }
        Console.WriteLine();
    }

    // ---------- 3. Show price with tax and discount (uses configuration values) ----------
    static void ShowPriceWithTaxAndDiscount()
    {
        Console.WriteLine("\n----- PRICE WITH TAX & DISCOUNT -----");

        Console.Write("Enter Product Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Product product = productService.GetAllProducts().Find(p => p.Id == id);

        if (product == null)
        {
            Console.WriteLine("Product not found.");
        }
        else
        {
            double priceWithTax = productService.CalculatePriceWithTax(product);
            double discountedPrice = productService.CalculateDiscountedPrice(product);

            Console.WriteLine($"Original Price: {product.Price:C}");
            Console.WriteLine($"Price with Tax: {priceWithTax:C}");
            Console.WriteLine($"Discounted Price: {discountedPrice:C}");
        }
        Console.WriteLine();
    }

    // ---------- 4. Check which products are low on stock (uses configuration value) ----------
    static void CheckLowStock()
    {
        Console.WriteLine("\n----- LOW STOCK PRODUCTS -----");

        List<Product> products = productService.GetAllProducts();
        bool foundAny = false;

        foreach (Product p in products)
        {
            if (productService.IsLowStock(p))
            {
                Console.WriteLine(p + "  <-- LOW STOCK");
                foundAny = true;
            }
        }

        if (!foundAny)
        {
            Console.WriteLine("No products are low on stock.");
        }
        Console.WriteLine();
    }
}
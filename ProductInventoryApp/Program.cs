using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        ProductRepository repo = new ProductRepository();

        // ---------- Hardcoded starting inventory ----------
        repo.AddProduct(new Product(1, "Laptop", 55000, "Electronics", 10));
        repo.AddProduct(new Product(2, "Mouse", 500, "Electronics", 50));
        repo.AddProduct(new Product(3, "Office Chair", 7000, "Furniture", 15));
        repo.AddProduct(new Product(4, "Desk", 12000, "Furniture", 8));
        repo.AddProduct(new Product(5, "Keyboard", 1500, "Electronics", 30));
        repo.AddProduct(new Product(6, "Monitor", 18000, "Electronics", 12));
        repo.AddProduct(new Product(7, "Bookshelf", 4500, "Furniture", 5));

        Console.WriteLine("Inventory loaded with 7 starting products.\n");

        bool running = true;

        // ---------- Main menu loop ----------
        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAllProducts(repo);
                    break;
                case "2":
                    AddNewProduct(repo);
                    break;
                case "3":
                    UpdateExistingProduct(repo);
                    break;
                case "4":
                    DeleteExistingProduct(repo);
                    break;
                case "5":
                    FindByCategory(repo);
                    break;
                case "6":
                    FindByPriceRange(repo);
                    break;
                case "7":
                    SortByPrice(repo);
                    break;
                case "8":
                    ShowTotalInventoryValue(repo);
                    break;
                case "9":
                    ShowTop5Expensive(repo);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Exiting. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Try again.\n");
                    break;
            }
        }
    }

    // ---------- Menu display ----------
    static void ShowMenu()
    {
        Console.WriteLine("===== PRODUCT INVENTORY MENU =====");
        Console.WriteLine("1. View All Products");
        Console.WriteLine("2. Add New Product");
        Console.WriteLine("3. Update Product");
        Console.WriteLine("4. Delete Product");
        Console.WriteLine("5. Find Products by Category");
        Console.WriteLine("6. Find Products by Price Range");
        Console.WriteLine("7. Sort Products by Price");
        Console.WriteLine("8. Show Total Inventory Value");
        Console.WriteLine("9. Show Top 5 Most Expensive Products");
        Console.WriteLine("0. Exit");
        Console.Write("Enter your choice: ");
    }

    // ---------- 1. View All Products ----------
    static void ViewAllProducts(ProductRepository repo)
    {
        Console.WriteLine("\n----- ALL PRODUCTS -----");
        List<Product> products = repo.GetAllProducts();

        if (products.Count == 0)
        {
            Console.WriteLine("No products in inventory.");
        }
        else
        {
            foreach (Product p in products)
            {
                Console.WriteLine(p);
            }
        }
        Console.WriteLine();
    }

    // ---------- 2. Add New Product  ----------
    static void AddNewProduct(ProductRepository repo)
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

        repo.AddProduct(new Product(id, name, price, category, stock));
        Console.WriteLine();
    }

    // ---------- 3. Update Product ----------
    static void UpdateExistingProduct(ProductRepository repo)
    {
        Console.WriteLine("\n----- UPDATE PRODUCT -----");

        Console.Write("Enter Id of product to update: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter new Price: ");
        double newPrice = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter new Stock: ");
        int newStock = Convert.ToInt32(Console.ReadLine());

        repo.UpdateProduct(id, newPrice, newStock);
        Console.WriteLine();
    }

    // ---------- 4. Delete Product  ----------
    static void DeleteExistingProduct(ProductRepository repo)
    {
        Console.WriteLine("\n----- DELETE PRODUCT -----");

        Console.Write("Enter Id of product to delete: ");
        int id = Convert.ToInt32(Console.ReadLine());

        repo.DeleteProduct(id);
        Console.WriteLine();
    }

    // ---------- 5. Find Products by Category  ----------
    static void FindByCategory(ProductRepository repo)
    {
        Console.WriteLine("\n----- FIND BY CATEGORY -----");

        Console.Write("Enter category name: ");
        string category = Console.ReadLine();

        List<Product> results = repo.GetProductsByCategory(category);

        if (results.Count == 0)
        {
            Console.WriteLine("No products found in this category.");
        }
        else
        {
            foreach (Product p in results)
            {
                Console.WriteLine(p);
            }
        }
        Console.WriteLine();
    }

    // ---------- 6. Find Products by Price Range (user input) ----------
    static void FindByPriceRange(ProductRepository repo)
    {
        Console.WriteLine("\n----- FIND BY PRICE RANGE -----");

        Console.Write("Enter minimum price: ");
        double minPrice = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter maximum price: ");
        double maxPrice = Convert.ToDouble(Console.ReadLine());

        List<Product> results = repo.GetProductsByPriceRange(minPrice, maxPrice);

        if (results.Count == 0)
        {
            Console.WriteLine("No products found in this price range.");
        }
        else
        {
            foreach (Product p in results)
            {
                Console.WriteLine(p);
            }
        }
        Console.WriteLine();
    }

    // ---------- 7. Sort Products by Price ----------
    static void SortByPrice(ProductRepository repo)
    {
        Console.WriteLine("\n----- PRODUCTS SORTED BY PRICE (LOW TO HIGH) -----");

        List<Product> sorted = repo.SortProductsByPrice();
        foreach (Product p in sorted)
        {
            Console.WriteLine(p);
        }
        Console.WriteLine();
    }

    // ---------- 8. Show Total Inventory Value ----------
    static void ShowTotalInventoryValue(ProductRepository repo)
    {
        Console.WriteLine("\n----- TOTAL INVENTORY VALUE -----");

        double total = repo.GetTotalInventoryValue();
        Console.WriteLine($"Total Value of All Stock: {total:C}");
        Console.WriteLine();
    }

    // ---------- 9. Show Top 5 Most Expensive Products ----------
    static void ShowTop5Expensive(ProductRepository repo)
    {
        Console.WriteLine("\n----- TOP 5 MOST EXPENSIVE PRODUCTS -----");

        List<Product> top5 = repo.GetTop5MostExpensiveProducts();
        foreach (Product p in top5)
        {
            Console.WriteLine(p);
        }
        Console.WriteLine();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

// This class is responsible for managing the collection of Products.
// It handles CRUD (Create, Read, Update, Delete) and LINQ queries.
public class ProductRepository
{
    // Private field - only this class can directly touch the list (encapsulation)
    private List<Product> products = new List<Product>();

   

    // CREATE - Add a new product to the collection
    public void AddProduct(Product product)
    {
        products.Add(product);
        Console.WriteLine($"Added: {product.Name}");
    }

    // READ - Get all products
    public List<Product> GetAllProducts()
    {
        return products;
    }

    // READ - Get a single product by Id
    public Product GetProductById(int id)
    {
        // FirstOrDefault returns the product if found, or null if not found
        return products.FirstOrDefault(p => p.Id == id);
    }

    // UPDATE - Update an existing product's details
    public void UpdateProduct(int id, double newPrice, int newStock)
    {
        Product product = GetProductById(id);

        if (product != null)
        {
            product.Price = newPrice;
            product.Stock = newStock;
            Console.WriteLine($"Updated: {product.Name}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }

    // DELETE - Remove a product by Id
    public void DeleteProduct(int id)
    {
        Product product = GetProductById(id);

        if (product != null)
        {
            products.Remove(product);
            Console.WriteLine($"Deleted: {product.Name}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }

  

    // 1. Find products by category
    public List<Product> GetProductsByCategory(string category)
    {
        return products.Where(p => p.Category.ToLower() == category.ToLower()).ToList();
    }

    // 2. Get products within a price range
    public List<Product> GetProductsByPriceRange(double minPrice, double maxPrice)
    {
        return products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).ToList();
    }

    // 3. Sort products by price (ascending)
    public List<Product> SortProductsByPrice()
    {
        return products.OrderBy(p => p.Price).ToList();
    }

    // 4. Calculate total inventory value (Price * Stock for every product, summed up)
    public double GetTotalInventoryValue()
    {
        return products.Sum(p => p.Price * p.Stock);
    }

    // 5. Find top 5 most expensive products
    public List<Product> GetTop5MostExpensiveProducts()
    {
        return products.OrderByDescending(p => p.Price).Take(5).ToList();
    }
}
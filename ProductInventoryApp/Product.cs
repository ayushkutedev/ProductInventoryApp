using System;

// This class represents a single Product in our inventory.
// It only holds data (properties) - no business logic here.
public class Product
{
    // Auto-properties - simple get/set, no extra validation needed
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }

    // Constructor - runs automatically when we create a new Product object
    public Product(int id, string name, double price, string category, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Category = category;
        Stock = stock;
    }

    // Override ToString() so Console.WriteLine(product) prints something readable
    public override string ToString()
    {
        return $"[{Id}] {Name} | Category: {Category} | Price: {Price:C} | Stock: {Stock}";
    }
}
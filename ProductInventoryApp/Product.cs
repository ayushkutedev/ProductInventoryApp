using System;
using System.ComponentModel.DataAnnotations;

// This class represents a single Product in our inventory.
// It only holds data (properties) - no business logic here.
// Data Annotations added below to enforce validation rules automatically.
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters.")]
    public string Name { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999999.99.")]
    public double Price { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; set; }

    [Range(0, 10000, ErrorMessage = "Stock must be between 0 and 10000.")]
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
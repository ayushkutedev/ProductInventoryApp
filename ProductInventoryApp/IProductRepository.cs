using System.Collections.Generic;

// This interface defines WHAT a ProductRepository must be able to do,
// without saying HOW it does it. Any class that implements this
// must provide these exact methods.
public interface IProductRepository
{
    void AddProduct(Product product);
    List<Product> GetAllProducts();
    Product GetProductById(int id);
    void UpdateProduct(int id, double newPrice, int newStock);
    void DeleteProduct(int id);

    List<Product> GetProductsByCategory(string category);
    List<Product> GetProductsByPriceRange(double minPrice, double maxPrice);
    List<Product> SortProductsByPrice();
    double GetTotalInventoryValue();
    List<Product> GetTop5MostExpensiveProducts();
}
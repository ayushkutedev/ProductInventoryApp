using System.Collections.Generic;

// This interface defines the BUSINESS LOGIC operations.
// Unlike the repository (which just stores/retrieves raw data),
// the service layer applies rules like tax, discounts, and validation.
public interface IProductService
{
    void AddProduct(Product product);
    List<Product> GetAllProducts();
    double CalculatePriceWithTax(Product product);
    double CalculateDiscountedPrice(Product product);
    bool IsLowStock(Product product);
}
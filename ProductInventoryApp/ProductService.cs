using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

// This class contains BUSINESS LOGIC - things like tax calculation,
// discounts, and low-stock checks. It depends on:
// 1. IProductRepository (for data access) - injected via constructor
// 2. IOptions<AppSettings> (for configuration values) - injected via constructor
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly AppSettings _settings;

    // CONSTRUCTOR INJECTION:
    // We don't create these objects ourselves with "new".
    // The DI container builds them and HANDS them to us here.
    public ProductService(IProductRepository repository, IOptions<AppSettings> options)
    {
        _repository = repository;
        _settings = options.Value; // .Value unwraps the actual AppSettings object
    }

    public void AddProduct(Product product)
    {
        _repository.AddProduct(product);
    }

    public List<Product> GetAllProducts()
    {
        return _repository.GetAllProducts();
    }

    // Uses TaxRate from configuration (appsettings.json) instead of a hardcoded number
    public double CalculatePriceWithTax(Product product)
    {
        return product.Price + (product.Price * _settings.TaxRate);
    }

    // Uses DiscountPercentage from configuration
    public double CalculateDiscountedPrice(Product product)
    {
        double discountAmount = product.Price * (_settings.DiscountPercentage / 100);
        return product.Price - discountAmount;
    }

    // Uses MinimumStockLevel from configuration to decide if stock is "low"
    public bool IsLowStock(Product product)
    {
        return product.Stock <= _settings.MinimumStockLevel;
    }
}
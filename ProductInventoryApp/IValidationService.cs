using System.Collections.Generic;

// This service actually CHECKS the Data Annotations we put on Product.cs
// (the [Required], [Range], [StringLength] tags).
public interface IValidationService
{
    bool ValidateProduct(Product product, out List<string> errors);
}
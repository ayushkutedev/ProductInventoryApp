using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// This class reads the Data Annotations on a Product object
// (Required, Range, StringLength) and checks if the actual data follows those rules.
public class ValidationService : IValidationService
{
    public bool ValidateProduct(Product product, out List<string> errors)
    {
        // ValidationContext + Validator are built into .NET -
        // they automatically scan an object's annotations and check them.
        var context = new ValidationContext(product);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(product, context, results, validateAllProperties: true);

        errors = new List<string>();
        foreach (var result in results)
        {
            errors.Add(result.ErrorMessage);
        }

        return isValid;
    }
}
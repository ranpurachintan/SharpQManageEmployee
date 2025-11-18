using System.ComponentModel.DataAnnotations;

namespace ManageEmployee.HelperClasses
{
    public class EmpValidator
    {
        public static bool TryValidate<T>(T model, out List<ValidationResult> results)
        {
            ValidationContext context = new ValidationContext(model, serviceProvider: null, items: null);
            results = [];
            return Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        }
    }
}

using pr3.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace pr3.Validators
{
    public class MenuItemValidator
    {
        public List<ValidationResult> Validate(Menu_Items menuItem)
        {
            var context = new ValidationContext(menuItem);
            var results = new List<ValidationResult>();

            Validator.TryValidateObject(menuItem, context, results, true);

            return results;
        }
    }
}
using pr3.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace pr3.Validators
{
    public class UserValidator
    {
        public List<ValidationResult> Validate(Users user)
        {
            var context = new ValidationContext(user);
            var results = new List<ValidationResult>();

            Validator.TryValidateObject(user, context, results, true);

            return results;
        }
    }
}
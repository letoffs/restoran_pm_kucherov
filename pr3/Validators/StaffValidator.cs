using pr3.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace pr3.Validators
{
    public class StaffValidator
    {
        public List<ValidationResult> Validate(Staff staff)
        {
            var context = new ValidationContext(staff);
            var results = new List<ValidationResult>();

            Validator.TryValidateObject(staff, context, results, true);

            if (staff.hire_date > DateTime.Now)
            {
                results.Add(new ValidationResult("Дата найма не может быть в будущем",
                    new[] { nameof(staff.hire_date) }));
            }

            if (staff.hire_date < new DateTime(2000, 1, 1))
            {
                results.Add(new ValidationResult("Дата найма не может быть раньше 2000 года",
                    new[] { nameof(staff.hire_date) }));
            }

            return results;
        }
    }
}
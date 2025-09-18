using System.ComponentModel.DataAnnotations;

namespace CLIENT.Attributes
{
<<<<<<< HEAD
    public class DateOfBirthValidationAttribute: ValidationAttribute
=======
    public class DateOfBirthValidationAttribute : ValidationAttribute
>>>>>>> b5b9186 (Done-Latest)
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly dateOfBirth)
            {
                var oneMonthAgo = DateOnly.FromDateTime(DateTime.Now.AddMonths(-1));
                if (dateOfBirth >= oneMonthAgo)
                {
                    return new ValidationResult("Date of Birth must be at least one month earlier than today.");
                }
            }
            return ValidationResult.Success;
        }
    }
<<<<<<< HEAD
}
=======
}
>>>>>>> b5b9186 (Done-Latest)

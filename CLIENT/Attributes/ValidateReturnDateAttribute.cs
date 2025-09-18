using System.ComponentModel.DataAnnotations;

namespace CLIENT.Attributes
{
<<<<<<< HEAD
    public class ValidateReturnDateAttribute: ValidationAttribute
=======
    public class ValidateReturnDateAttribute : ValidationAttribute
>>>>>>> b5b9186 (Done-Latest)
    {
        private readonly string _compareToProperty;

        public ValidateReturnDateAttribute(string compareToProperty)
        {
            _compareToProperty = compareToProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var flightTypeProperty = validationContext.ObjectType.GetProperty("flightType");
            var flightType = (string)flightTypeProperty.GetValue(validationContext.ObjectInstance);

            if (flightType == "roundtrip" && value == null)
            {
                return new ValidationResult("Return date is required for a round trip.");
            }

            var compareToProperty = validationContext.ObjectType.GetProperty(_compareToProperty);
            var compareToValue = (DateOnly)compareToProperty.GetValue(validationContext.ObjectInstance);

            if (value != null && (DateOnly)value < compareToValue)
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}

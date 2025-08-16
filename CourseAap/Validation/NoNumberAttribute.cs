using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CourseAap.Validation
{
    public class NoNumberAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var stringValue = value.ToString();

            bool isValid = !Regex.IsMatch(stringValue, @"\d");

            return isValid ? ValidationResult.Success : new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} cannot contain numbers.";
        }
    }
}
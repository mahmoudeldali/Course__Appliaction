using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CourseAap.Models.Validation
{
    public class NoNumberAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null)
                return true; // مش هنكسر الفاليديشن لو الحقل فاضي، ده شغل Required

            var stringValue = value.ToString();
            return !Regex.IsMatch(stringValue, @"\d"); // بيرجع false لو فيه أرقام
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} cannot contain numbers.";
        }
    }
}

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PRN232.Lab2.API.Validators
{
    [AttributeUsage(AttributeTargets.Property)]
    public class FptuStudentCodeAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value == null) return ValidationResult.Success;
            var code = value.ToString()!;
            if (!Regex.IsMatch(code, @"^[A-Z]{2}\d{6}$"))
                return new ValidationResult("Student code must follow FPTU format (e.g., SE198866, CE187937)");
            return ValidationResult.Success;
        }
    }
}

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PRN232.Lab3.StudentService.Services.Validators
{
    [AttributeUsage(AttributeTargets.Property)]
    public class FptuStudentCodeAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value == null) return ValidationResult.Success;
            var code = value.ToString()!;
            if (!Regex.IsMatch(code, @"^[A-Z]{2}\d{5}$"))
                return new ValidationResult("Student code must follow FPTU format (e.g., SE19886, CE18793)");
            return ValidationResult.Success;
        }
    }
}

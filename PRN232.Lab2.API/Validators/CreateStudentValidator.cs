using FluentValidation;
using PRN232.Lab2.Services.Models.Request;

namespace PRN232.Lab2.API.Validators
{
    public class CreateStudentValidator : AbstractValidator<CreateStudentRequest>
    {
        public CreateStudentValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
            RuleFor(x => x.DateOfBirth).NotEmpty().LessThan(DateTime.Now);
        }
    }
}

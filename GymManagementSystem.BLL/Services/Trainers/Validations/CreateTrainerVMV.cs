using FluentValidation;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;

namespace GymManagementSystem.BLL.Services.Trainers.Validations
{
    public class CreateTrainerVMV : AbstractValidator<CreateTrainerVM>
    {
        public CreateTrainerVMV()
        {
            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Phone number must start with 010, 011, 012, or 015 and be 11 digits.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required.")
                .Must(dob => dob < DateOnly.FromDateTime(DateTime.Today)) /**/
                .WithMessage("Date of birth must be in the past.");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required.");

            RuleFor(x => x.BuildingNumber)
                .MinimumLength(1).WithMessage("Building number must be greater than 0.");

            RuleFor(x => x.Street)
                .NotEmpty().WithMessage("Street is required.")
                .MaximumLength(100).WithMessage("Street must not exceed 100 characters.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(100).WithMessage("City must not exceed 100 characters.");

            RuleFor(x => x.Speciality)
                .NotEmpty().WithMessage("Specialty is required.");
        }
    }
}

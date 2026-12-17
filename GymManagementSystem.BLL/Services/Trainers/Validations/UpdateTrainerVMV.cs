using FluentValidation;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Trainers.Validations
{
    public class UpdateTrainerVMV : AbstractValidator<UpdateTrainerVM>
    {
        public UpdateTrainerVMV()
                {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required.").Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Phone number must start with 010, 011, 012, or 015 and be 11 digits.");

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

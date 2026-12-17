using FluentValidation;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Sessions.Validations
{
    public class CreateSessionVMV : AbstractValidator<CreateSessionVM>
    {
        public CreateSessionVMV()
        {
            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required")
                .Length(10, 500)
                .WithMessage("Description must be between 10 and 500 characters");

            RuleFor(x => x.Capacity)
                .InclusiveBetween(0, 25)
                .WithMessage("Capacity must be between 0 and 25");

            RuleFor(x => x.StartDate)
                .NotEmpty()
                .WithMessage("Start date is required");

            RuleFor(x => x.EndDate)
                .NotEmpty()
                .WithMessage("End date is required");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("End date must be after start date");

            RuleFor(x => x.TrainerId)
                .GreaterThan(0)
                .WithMessage("Trainer is required");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .WithMessage("Category is required");
        }
    }
}

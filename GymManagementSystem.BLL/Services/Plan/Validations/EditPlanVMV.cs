using FluentValidation;
using GymManagementSystem.BLL.Services.Plan.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Plan.Validations
{
    public class EditPlanVMV : AbstractValidator<EditPlanVM>
    {
        public EditPlanVMV()
        {
            RuleFor(x=> x.Name).NotEmpty().NotNull().WithMessage("Required").MaximumLength(50).Matches((@"^[a-zA-Z\s]+$"));
            RuleFor(x => x.Description).NotEmpty().NotNull().WithMessage("Required").MaximumLength(200);
            RuleFor(x => x.Price).NotEmpty().NotNull().WithMessage("Required").PrecisionScale(10, 2, ignoreTrailingZeros: true).ExclusiveBetween(1,10000).WithMessage("Between 1 and 10000");
            RuleFor(x => x.DurationInDays).ExclusiveBetween(1, 365);
        }
    }
}

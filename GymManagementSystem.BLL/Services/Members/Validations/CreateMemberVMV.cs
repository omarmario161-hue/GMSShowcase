using FluentValidation;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.Validations
{
    public class CreateMemberVMV : AbstractValidator<CreateMemberViewModel>
    {
        public CreateMemberVMV()
        {
            RuleFor(x => x.photofile).NotNull().WithName("Profile Photo").WithMessage("Required");
            RuleFor(x => x.Name).NotNull().WithMessage("Required").Matches(@"^[a-zA-Z\s]+$").WithMessage("Must Only Contain Letters");
            RuleFor(x => x.Email).EmailAddress().NotEmpty().WithMessage("Required").WithMessage("Must Be A Valid Email Address");
            RuleFor(x => x.Phone).NotNull().WithMessage("Required").Matches(@"^(010|011|012|015)\d{8}$").WithMessage("Must Be Valid Egyptian Number");
            RuleFor(x => x.DateOfBirth).NotNull().WithMessage("Required");
            RuleFor(x => x.Gender).NotNull().WithMessage("Required");
            RuleFor(x => x.BuildingNumber).NotNull().WithMessage("Required").InclusiveBetween(1, 9000).WithMessage("From 1 To 9000");
            RuleFor(x => x.City).NotNull().WithMessage("Required").MaximumLength(100).MinimumLength(2).WithMessage("Must Be At Least Two Letters And 100 Letters").Matches(@"^[a-zA-Z\s]+$").WithMessage("Must Contain Only Letters");
            RuleFor(x => x.Street).NotNull().WithMessage("Required").MaximumLength(200).MinimumLength(2).WithMessage("Must Be At Least Two Character And 200 Character").Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("Must Contain Only Letters And Numbers");


        }
    }
}

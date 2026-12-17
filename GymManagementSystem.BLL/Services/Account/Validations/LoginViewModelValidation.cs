using FluentValidation;
using GymManagementSystem.BLL.Services.Account;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Account.Validations
{
    public class LoginViewModelValidation : AbstractValidator<LoginViewModel>
    {
        public LoginViewModelValidation()
        {
            RuleFor(x => x.Email).NotNull().WithMessage("Email Required");
            RuleFor(x => x.Password).NotNull().WithMessage("Password Required");
        }
    }
}

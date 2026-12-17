using FluentValidation;
using FluentValidation.AspNetCore;
using GymManagementSystem.BLL.Services.Account;
using GymManagementSystem.BLL.Services.Members.Validations;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.BLL.Services.Plan.Validations;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;

namespace GymManagementSystem.PL.Extensions
{
    public static class AddFluentExtension
    {
        public async static Task ApplyValidators(this WebApplicationBuilder builder)
        {
            builder.Services.AddValidatorsFromAssemblyContaining<CreateMemberVMV>();
            builder.Services.AddValidatorsFromAssemblyContaining<HealthRecordViewModel>();
            builder.Services.AddValidatorsFromAssemblyContaining<MemberToUpdateViewModel>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateSessionVM>();
            builder.Services.AddValidatorsFromAssemblyContaining<LoginViewModel>();
            builder.Services.AddValidatorsFromAssemblyContaining<EditPlanVMV>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateTrainerVM>();
            builder.Services.AddValidatorsFromAssemblyContaining<UpdateTrainerVM>();
            builder.Services.AddFluentValidationAutoValidation();// Not Working!!!
        }
    }
}

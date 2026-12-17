using FluentValidation;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;

namespace GymManagementSystem.BLL.Services.Memberships.Validations
{
    public class CreateMembershipVMV : AbstractValidator<CreateMembershipVM>
    {
        public CreateMembershipVMV()
                {
                    //RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date Cannot Be Empty!").NotNull().WithMessage("End Date Cannot Be Null!");
                } // Data Annotation was Used Instead!!!
    }
}

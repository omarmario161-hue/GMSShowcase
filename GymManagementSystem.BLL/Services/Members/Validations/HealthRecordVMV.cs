using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.Validations
{
    public class HealthRecordVMV : AbstractValidator<ViewModels.HealthRecordViewModel>
    {
        public HealthRecordVMV()
        {
            RuleFor(x => x.Height).Length(1,300);
            RuleFor(x => x.Weight).Length(1, 300);
            RuleFor(x => x.BloodType).Length(1, 300);
        }
    }
}

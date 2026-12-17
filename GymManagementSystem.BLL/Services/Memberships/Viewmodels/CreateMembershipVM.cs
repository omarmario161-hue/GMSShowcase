using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.Services.Memberships.Viewmodels
{
    public class CreateMembershipVM
    {
        [Required(ErrorMessage = "Must Not Be Empty!")]
        public int PlanId { get; set; }
        [Required(ErrorMessage = "Must Not Be Empty!")]
        public int MemberId { get; set; }

    }
}

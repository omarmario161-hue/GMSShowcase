using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.ViewModels
{
    public class MemberDetailViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!; // From GymUser

        public string Email { get; set; } = default!; // From GymUser

        public string Phone { get; set; } = default!; // From GymUser

        public string Gender { get; set; } = default!; // From GymUser and we want it to show as string!!

        public string? Photo { get; set; } // From Member 

        public string PlanName { get; set; } = default!;
        
        public string? MembershipStartDate { get; set; }

        public string? MembershipEndDate { get; set; }

        public int BuildingNumber { get; set; }

        public string? DateOfBirth { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        //public string Address => $"{City}, {Street}, {BuildingNumber}";
    }
}

using GymManagementSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.ViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; } // From Member Not BE Like Mostafa

        public string Name { get; set; } = default!; // From GymUser

        public string Email { get; set; } = default!; // From GymUser

        public string Phone { get; set; } = default!; // From GymUser

        public string Gender { get; set; } = default!; // From GymUser and we want it to show as string!!

        public string? Photo { get; set; } // From Member 
    }
}

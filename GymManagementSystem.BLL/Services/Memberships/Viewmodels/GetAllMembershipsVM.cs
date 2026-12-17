using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Memberships.Viewmodels
{
    public class GetAllMembershipsVM
    {
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}

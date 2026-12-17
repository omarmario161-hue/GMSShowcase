using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Memberships.Viewmodels
{
    public class MembershipForMemberVM
    {
        public string MemberName { get; set; }
        public string PlanName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Status { get; set; }
        public double? RemainingDays
        {
            get {
                return (EndDate - DateTime.Now).TotalDays;
            }
        }
    }
}

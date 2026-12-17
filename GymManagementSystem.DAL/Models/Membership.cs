using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class Membership : BaseEntity
    {
        public Member Member { get; set; } = default;

        public int MemberId { get; set; } = default;

        public Plan Plan { get; set; } = default;

        public int PlanId { get; set; } = default;

        // StartDate --> CreatedAt from base Entity

        public DateTime EndDate { get; set; } = default;

        public String Status => EndDate > DateTime.Now && CreatedAt <= DateTime.Now ? "Active" : "Expired"; //DERIVED ATTRIBUTE

        public bool IsActive => EndDate > DateTime.Now && CreatedAt <= DateTime.Now; //Interesting ATTRIBUTE
    }
}

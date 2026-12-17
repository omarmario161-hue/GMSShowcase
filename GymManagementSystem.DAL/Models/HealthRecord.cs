using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class HealthRecord : BaseEntity
    {
        public int Id { get; set; }

        public string Height { get; set; } = default;

        public string Weight { get; set; } = default;

        public string BloodType { get; set; }

        public string? Note { get; set; }

        public Member Member { get; set; } = default;

        public int MemberId { get; set; } // One to One Mand Between Member
    }
}

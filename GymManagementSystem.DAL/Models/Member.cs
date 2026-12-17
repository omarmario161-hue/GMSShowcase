using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class Member : GymUser
    {
        public int Id { get; set; }

        // JoinedDate => CreatedAt
        public string? Photo { get; set; }

        public int BuildingNumber { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public HealthRecord HealthRecord { get; set; } = default; // One to One Mand Between HR

        public ICollection<Membership> Memberships { get; set; } = default;

        public ICollection<MemberSession> Sessions { get; set; }
    }
}

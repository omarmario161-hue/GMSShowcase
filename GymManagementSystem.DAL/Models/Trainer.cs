using GymManagementSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class Trainer : GymUser
    {
        public int Id { get; set; }

        // HiredDate => CreatedAt

        public Specialty Specialty { get; set; }

        public string BuildingNumber { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}

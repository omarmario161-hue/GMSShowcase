using GymManagementSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Trainers.Viewmodels
{
    public class GetTrainerDetailsVM
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
        public Specialty Specialty { get; set; }
        public string BuildingNumber { get; set; }

        public string City { get; set; }

        public string Street { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

    }
}

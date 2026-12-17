using GymManagementSystem.DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Trainers.Viewmodels
{
    public  class UpdateTrainerVM
    {
        public Specialty Speciality { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        // Not Displayed To Change!
        public string Name { get; set; }
        public int Id { get; set; }
    }
}

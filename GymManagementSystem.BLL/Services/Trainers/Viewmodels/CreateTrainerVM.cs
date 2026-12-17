

using GymManagementSystem.DAL.Models.Enums;

namespace GymManagementSystem.BLL.Services.Trainers.Viewmodels
{
    public class CreateTrainerVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public Specialty Speciality { get; set; }
    }
}

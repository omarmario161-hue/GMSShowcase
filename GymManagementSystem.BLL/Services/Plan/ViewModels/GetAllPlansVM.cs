using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Plan.ViewModels
{
    public class GetAllPlansVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationInDays { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }

    }
}

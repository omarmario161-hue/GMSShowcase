using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.ViewModels
{
    public  class HealthRecordViewModel
    {
        public string Height { get; set; }

        public string Weight { get; set; }
        public string BloodType { get; set; } = default!;
        public string? Note { get; set; } = default!;
    }
}

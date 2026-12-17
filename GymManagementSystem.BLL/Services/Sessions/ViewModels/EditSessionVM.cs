using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Sessions.ViewModels
{
    public class EditSessionVM
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
    }
}

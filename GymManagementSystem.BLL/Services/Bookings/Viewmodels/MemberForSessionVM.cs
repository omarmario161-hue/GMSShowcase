using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.Services.Bookings.Viewmodels
{
    public class MemberForSessionVM
    {
        public int MemberId { get; set; }
        public int SessionId { get; set; }
        public string MemberName { get; set; }
        public string BookedDate { get; set; }
        public bool Attended { get; set; } = false;
    }
}

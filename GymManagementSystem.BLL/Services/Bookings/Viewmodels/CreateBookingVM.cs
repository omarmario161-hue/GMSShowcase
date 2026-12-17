using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.BLL.Services.Bookings.Viewmodels
{
    public class CreateBookingVM
    {
        [Required(ErrorMessage = "Must Not Be Empty!")]
        public int MemberId  { get; set; }
        [Required(ErrorMessage = "Must Not Be Empty!")]
        public int SessionId  { get; set; }
    }
}

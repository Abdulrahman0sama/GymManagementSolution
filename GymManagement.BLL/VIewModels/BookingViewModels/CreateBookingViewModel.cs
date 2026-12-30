using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.VIewModels.BookingViewModels
{
    public class CreateBookingViewModel
    {
        [Required(ErrorMessage = "Member is required")]
        public int MemberId { get; set; }
        public int SessionId { get; set; }
    }
}

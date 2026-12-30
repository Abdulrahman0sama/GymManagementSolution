namespace GymManagement.BLL.VIewModels.BookingViewModels
{
    public class MemberForSessionViewModel
    {
        public int MemberId { get; set; }
        public int SessionId { get; set; }
        public string MemberName { get; set; } = default!;
        public DateOnly BookingDate { get; set; }
        public bool IsAttended { get; set; }
    }
}

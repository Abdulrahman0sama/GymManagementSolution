namespace GymManagement.BLL.VIewModels.MembershipViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
    }
}

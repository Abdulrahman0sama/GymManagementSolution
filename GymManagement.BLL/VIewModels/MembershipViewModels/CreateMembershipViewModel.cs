using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.VIewModels.MembershipViewModels
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage = "Plan is required")]
        public int PlanId { get; set; }

        [Required(ErrorMessage = "Member is required")]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
    }
}

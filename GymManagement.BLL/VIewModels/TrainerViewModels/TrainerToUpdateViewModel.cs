using GymManagement.DAL.Data.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.VIewModels.TrainerViewModels
{
    public class TrainerToUpdateViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Invalid Egyptian phone number")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public int BuildingNumber { get; set; }

        [Required]
        public string Street { get; set; } = default!;

        [Required]
        public string City { get; set; } = default!;

        [Required]
        public Specialty Specialty { get; set; }
    }
}

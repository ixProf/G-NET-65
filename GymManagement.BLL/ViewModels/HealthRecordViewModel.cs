using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.ViewModels;

public class HealthRecordViewModel
{
    [Required]
    [Range(0.1, 300, ErrorMessage = "Height must be greater than 0")]
    public decimal? Height { get; set; }

    [Required]
    [Range(0.1, 500, ErrorMessage = "Weight must be greater than 0")]
    public decimal? Weight { get; set; }

    [Required(ErrorMessage = "Blood Type Is Required")]
    [StringLength(3, ErrorMessage = "Blood type must be 3 characters or less")]
    public string BloodType { get; set; } = default!;

    [MaxLength(500)]
    public string? Note { get; set; } = default!;
}

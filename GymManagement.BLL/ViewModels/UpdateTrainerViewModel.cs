using System.ComponentModel.DataAnnotations;
using GymManagement.DAL.Models;

namespace GymManagement.BLL.ViewModels;

public class UpdateTrainerViewModel
{
    [Required, MaxLength(100), EmailAddress]
    [RegularExpression(@"^[^@\s]+@[^@\s]+[.][^@\s]+$", ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = "";

    [Required, Phone, MaxLength(11)]
    [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number.")]
    public string Phone { get; set; } = "";

    [Required, Display(Name = "Building Number")]
    public int? BuildingNumber { get; set; }

    [Required, MaxLength(30)]
    public string Street { get; set; } = "";

    [Required, MaxLength(30)]
    public string City { get; set; } = "";

    [Required, EnumDataType(typeof(Specialty)), Display(Name = "Specialty")]
    public Specialty? Specialties { get; set; }
}

using System.ComponentModel.DataAnnotations;
using GymManagement.DAL.Models;

namespace GymManagement.BLL.ViewModels;

public class CreateTrainerViewModel : UpdateTrainerViewModel
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = "";

    [Required, DataType(DataType.Date), Display(Name = "Date of Birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Required, EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }
}

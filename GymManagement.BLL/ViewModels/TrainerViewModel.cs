namespace GymManagement.BLL.ViewModels;

public class TrainerViewModel : CreateTrainerViewModel
{
    public int Id { get; set; }
    public string Address => $"{BuildingNumber} {Street}, {City}";
}

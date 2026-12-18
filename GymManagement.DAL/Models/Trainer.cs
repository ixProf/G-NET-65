namespace GymManagement.DAL.Models;

public class Trainer : GymUser
{
    public required Specialty Specialty { get; set; }
    public DateTime HireDate { get; set; }

    public ICollection<Session> Sessions { get; set; } = [];
}

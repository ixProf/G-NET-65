namespace GymManagement.DAL.Models;

public class Category
{
    public int Id { get; set; }
    public required string CategoryName { get; set; }

    public ICollection<Session> Sessions { get; set; } = [];
}

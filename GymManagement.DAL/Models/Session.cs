namespace GymManagement.DAL.Models;

public class Session
{
    public int Id { get; set; }
    public required string Description { get; set; }
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
}

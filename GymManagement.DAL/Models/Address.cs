namespace GymManagement.DAL.Models;

public class Address
{
    public int BuildingNumber { get; set; }
    public required string Street { get; set; }
    public required string City { get; set; }
}

namespace Assignment_OOP_4;

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }


    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"Seat: {SeatNumber}");
    }
}
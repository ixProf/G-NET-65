namespace Assignment_OOP_5;

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; } = string.Empty;

    protected override string TicketType => "Standard";

    protected override string SpecificDetails => $"Seat: {SeatNumber} | ";
}

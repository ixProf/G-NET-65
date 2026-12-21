namespace Assignment_OOP_5;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }

    public decimal ServiceFee { get; set; }

    protected override string TicketType => "VIP";

    protected override string SpecificDetails => $"Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee:0.##} | ";
}

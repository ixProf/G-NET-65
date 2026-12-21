namespace Assignment_OOP_6;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }

    public decimal ServiceFee { get; set; }

    public override string TicketType => "VIP";

    // VIP: the service fee is already included in Price, then 14% tax is added
    public override decimal CalculateFinalPrice()
    {
        return Price * 1.14m;
    }

    protected override string SpecificDetails => $"Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee:0.##} | ";
}

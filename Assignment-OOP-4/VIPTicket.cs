namespace Assignment_OOP_4;

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }

    public decimal ServiceFee { get; set; }


    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"Lounge: {LoungeAccess} | Service Fee: {ServiceFee} EGP");
    }
}
namespace Assignment_OOP_4;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }


    public override void PrintTicket()
    {
        base.PrintTicket();
        Console.WriteLine($"IMAX 3D: {(Is3D ? "Yes" : "No")}");
    }
}
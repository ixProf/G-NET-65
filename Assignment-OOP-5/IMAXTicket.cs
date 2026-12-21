namespace Assignment_OOP_5;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    protected override string TicketType => "IMAX";

    protected override string SpecificDetails => $"3D: {(Is3D ? "Yes" : "No")} | ";
}

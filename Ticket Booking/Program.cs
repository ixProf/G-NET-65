using System;

enum TicketType
{
    Standard,
    VIP,
    IMAX
}

struct Seat
{
    public char Row;
    public int Number;

    public Seat(char row, int number)
    {
        Row = row;
        Number = number;
    }
}

class Ticket
{
    public string MovieName;
    public TicketType Type;
    public Seat Seat;
    private double Price;

    public Ticket(string movieName, TicketType type, Seat seat, double price)
    {
        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }

    public Ticket(string movieName)
        : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
    {
    }

    public double CalcTotal(double taxPercent)
    {
        return Price + (Price * taxPercent / 100);
    }

    public void ApplyDiscount(ref double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount;
            discountAmount = 0;
        }
    }

    public void PrintTicket()
    {
        Console.WriteLine($"Movie    : {MovieName}");
        Console.WriteLine($"Type     : {Type}");
        Console.WriteLine($"Seat     : {Seat.Row}{Seat.Number}");
        Console.WriteLine($"Price    : {Price:F2}");
    }
}

class Program
{
    static void Main()
    {
        const double TAX = 14;

        Console.Write("Enter Movie Name: ");
        string movie = Console.ReadLine();

        Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
        TicketType type = (TicketType)int.Parse(Console.ReadLine());

        Console.Write("Enter Seat Row (A, B, C...): ");
        char row = char.Parse(Console.ReadLine());

        Console.Write("Enter Seat Number: ");
        int number = int.Parse(Console.ReadLine());

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Enter Discount Amount: ");
        double discount = double.Parse(Console.ReadLine());

        Ticket ticket = new Ticket(movie, type, new Seat(row, number), price);

        Console.WriteLine("\n===== Ticket Info =====");
        ticket.PrintTicket();
        Console.WriteLine($"Total ({TAX}% tax) : {ticket.CalcTotal(TAX):F2}");

        Console.WriteLine("\n===== After Discount =====");
        Console.WriteLine($"Discount Before : {discount:F2}");

        ticket.ApplyDiscount(ref discount);

        Console.WriteLine($"Discount After  : {discount:F2}");
        ticket.PrintTicket();
        Console.WriteLine($"Total ({TAX}% tax) : {ticket.CalcTotal(TAX):F2}");
    }
}
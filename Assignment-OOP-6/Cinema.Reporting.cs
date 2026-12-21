namespace Assignment_OOP_6;

// File 3: reporting (printing all tickets, statistics)
public partial class Cinema
{
    public void PrintAllTickets()
    {
        Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");

        for (int i = 0; i < count; i++)
        {
            tickets[i].Print();
        }
    }


    public void ShowStatistics()
    {
        int booked = 0;

        for (int i = 0; i < count; i++)
        {
            if (tickets[i].IsBooked)
            {
                booked++;
            }
        }

        Console.WriteLine("\n--- Cinema Statistics ---");
        Console.WriteLine($"Total Tickets : {count}");
        Console.WriteLine($"Booked        : {booked}");
        Console.WriteLine($"Not Booked    : {count - booked}");
        Console.WriteLine($"Total Revenue : {tickets[..count].CalculateTotalRevenue():F2}");
    }
}

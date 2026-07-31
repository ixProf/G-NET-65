namespace MovieBooking
{
    public class Cinema
    {
        private const int Capacity = 20;
        private Ticket[] tickets = new Ticket[Capacity];

        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= Capacity)
                    return null;
                return tickets[index];
            }
            set
            {
                if (index < 0 || index >= Capacity)
                    return;
                tickets[index] = value;
            }
        }

        public Ticket this[string movieName]
        {
            get
            {
                foreach (var t in tickets)
                {
                    if (t != null && t.MovieName == movieName)
                        return t;
                }
                return null;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
    }
}

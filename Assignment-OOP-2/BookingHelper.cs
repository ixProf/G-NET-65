namespace MovieBooking
{
    public static class BookingHelper
    {
        private static int referenceCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return total * 0.90;

            return total;
        }

        public static string GenerateBookingReference()
        {
            referenceCounter++;
            return $"BK-{referenceCounter}";
        }
    }
}

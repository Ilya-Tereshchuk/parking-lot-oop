using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            var lot = new ParkingLot();

            ParkingRules.HourlyRate = 50;
            lot.AddTicket(new Ticket("AA1111BB", 2));

            ParkingRules.HourlyRate = 60;
            lot.AddTicket(new Ticket("AA2222BB", 3));

            ParkingRules.HourlyRate = 70;
            lot.AddTicket(new Ticket("AA3333BB", 1));

            Console.WriteLine($"{lot.GetTotalRevenue()} {ParkingRules.Currency}");
        }
    }
}
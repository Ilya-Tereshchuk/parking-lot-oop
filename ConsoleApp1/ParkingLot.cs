using System;
using System.Collections.Generic;

using System.Text;

namespace ConsoleApp1
{
    public class ParkingLot
    {
        private readonly List<Ticket> _tickets = new();

        public void AddTicket(Ticket ticket)
        {
            _tickets.Add(ticket);
        }
        public int  GetTotalRevenue()
        {
            int total = 0;
            foreach (Ticket ticket in _tickets)
            {
                total += ticket.Hours * ParkingRules.HourlyRate;
               
            }
            return total;
        }





    }

  
}

using System;
using System.Diagnostics.CodeAnalysis;
namespace ConsoleApp1
{
    public class Ticket 
    {
        public required string Plate;
        public required int Hours;

        public readonly DateTime EntryTime;
        [SetsRequiredMembers]
        public Ticket(string plate, int hours)
        {
            Plate = plate;
            Hours = hours;
            EntryTime = DateTime.Now;
        }
    }

}

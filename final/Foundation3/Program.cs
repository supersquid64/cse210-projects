using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
        {
            Address address1 = new Address("123 Main Street", "Rexburg", "Idaho", "USA");
            Address address2 = new Address("45 King Street", "Toronto", "Ontario", "Canada");
            Address address3 = new Address("789 Park Avenue", "Salt Lake City", "Utah", "USA");

            Lecture lecture = new Lecture("Technology and the Future", "A lecture about how technology will change our world.", "01/15/2027", "6:00 PM", address1, "Dr. John Smith", 150);

            Reception reception = new Reception("Company Celebration", "A celebration for employees and their families.", "02/20/2027", "7:00 PM", address2, "rsvp@company.com");

            OutdoorGathering outdoorGathering = new OutdoorGathering("Summer Music Festival", "An outdoor music festival with live performances.", "06/10/2027", "4:00 PM", address3, "Sunny with a high of 82 degrees.");

            List<Event> events = new List<Event>();
            events.Add(lecture);
            events.Add(reception);
            events.Add(outdoorGathering);

            foreach(Event eventItem in events)
            {
                Console.WriteLine("STANDARD DETAILS");
                Console.WriteLine(eventItem.GetStandardDetails());

                Console.WriteLine("\nFULL DETAILS");
                Console.WriteLine(eventItem.GetFullDetails());

                Console.WriteLine("\nSHORT DESCRIPTION");
                Console.WriteLine(eventItem.GetShortDescription());

                Console.WriteLine("\n------------------------------\n");
            }
        }
}
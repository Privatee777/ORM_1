using ORM_1.Models;

namespace ORM_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new FlightDbContext();
            var cities = db.Cities.ToList();
            foreach (var city in cities)
            {
                Console.WriteLine(city.Name);
            }


            var airplanes = db.Airplanes.ToList();
            foreach (var airplane in airplanes)
            {
                Console.WriteLine(airplane.Name);
            }


            var schedules = db.Schedules.ToList();
            foreach (var schedule in schedules)
            {
                Console.WriteLine(schedule.Id);
            }


            var tickets = db.Tickets.ToList();
            foreach (var ticket in tickets)
            {
                Console.WriteLine(ticket.FlightType);
            }
        }
    }
}

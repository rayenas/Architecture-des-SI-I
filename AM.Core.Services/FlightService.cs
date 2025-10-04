using AM.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{

    public class FlightService : IFlightService
    {



        public IList<Flight> Flights { get; set; }




        public IList<Flight> GetDailyFlight()//1sayi .Date traja3 date akhou / .day trja3li numero mta3 nhar fi chhar 
        {
            return Flights.Where(f=>f.FlightDate.Date == DateTime.Now.Date).ToList();
                 
        }






        public IList<DateTime> GetFlightDates(string destination)
        {
            IList<DateTime> dates = new List<DateTime>();
            foreach (var flight in Flights)
            {
                if (flight.Destination == destination)
                {
                    dates.Add(flight.FlightDate);
                }
            }
            return dates;
            //LINQ Integré
                       // return (from f in Flights
                      //       where f.Destination = destination
                     //     select f.flightDate).tolist();
          //Fct avancee
                   // return Flights.Where(f=> f.Destination == destination).Select(f => f.FlightDate).ToList();
        }

      



        public int GetLateFlight() //2sayi AddMinutes tzid bi minutes
        {
            DateTime Now = DateTime.Now;
            DateTime sevenDays = Now.AddDays(-7);

            return Flights.Where(f => f.FlightDate >= sevenDays && f.FlightDate <= Now).Count(f => f.FlightDate.AddMinutes(f.EstimateDuration) < f.EffectiveArrival); 
        }




        public IList<Flight>  GetLongFlight() {

            IList<Flight> flights = new List<Flight>();
            foreach (var flight in Flights)
               {
                   if (flight.EstimateDuration > 120)
                      {
                     flights.Add(flight);
                      }
               }
         //return flights;
         return flights.Where(f=> f.EstimateDuration > 120).ToList();
        }





        public void ShowFlightDetails(Flight flight)
        {
            Console.WriteLine("FlightDate : " + flight.FlightDate + " Destination : " + flight.Destination);

        }





        public void ShowGroupedFlights()//4sayi
        {
            var groupe = (IList<Flight>)Flights.GroupBy(f => f.Destination).ToList();
           
            
            foreach(var g in groupe)
            { 

               foreach (var flight in g.Destination)
                 {
                       Console.WriteLine(flight);
                  }
            }
        }

        




        public void ShowUnusedPlane()//3sayi RAKEZ FAHA 
        {

            //DateTime Now = DateTime.Now;
            //DateTime année = Now.AddYears(1);
            //var fl = Flights.Where(f => f.FlightDate > année).ToList();
            //foreach (var f in fl)
            //Console.WriteLine(f);
            var planes = from p in Flights.Select(f => f.MyPlane)
                         where p.Flights.Where(f=>f.FlightDate.Year == DateTime.Now.Year).Count() == 0
                         select p;
            foreach (var plane in planes)
            {
                Console.WriteLine(plane); 
            }

        }
        





        //00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000
        public IList<Plane> GetLateFlightt()// TotalMinutes t7awil li minutes  
        {
            return (from Flight in Flights
                    where (Flight.FlightDate.Date <= DateTime.Now.Date && Flight.FlightDate.Date >= DateTime.Now.Date.AddDays(-7))
                          || ((Flight.EffectiveArrival - Flight.FlightDate).TotalMinutes > Flight.EstimateDuration)
                    select Flight.MyPlane).Distinct().ToList();
                          

        }






        


        //bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb
        public int GetLateFlightDetails()
        {
            return Flights.Where(f => f.FlightDate.Date == DateTime.Now.Date).Count(f => f.FlightDate.AddMinutes(f.EstimateDuration) < f.EffectiveArrival);
        }

       


        //ccccccccccccccccccccccccccccccccccccc
        public IList<Plane> GetSuperPlane()
        {
            return Flights.Select(f => f.MyPlane)
                .Where(p => p.Flights.Any(f => f.FlightDate.Year == DateTime.Now.Year && f.FlightDate.AddMinutes(f.EstimateDuration) >= f.EffectiveArrival)).ToList();
        }

        //dddddddddddddddddddddddddddddddddddddddddddddddd
        public int GetFlight() 
        {
            return (from Flight in Flights where Flight.FlightDate.Date == DateTime.Now.Date && Flight.EstimateDuration > 180 select Flight).Count();
                               
        }



        //aaaaaaaaaaaaaaaaaaaaaaaaaaaa
        public void ShowSuperPassenge()
        {
            var superPassenger = Flights
                .Where(f => f.FlightDate.Year == DateTime.Now.Year - 1).SelectMany(f => f.Passengers)

                .GroupBy(p => p)
                .OrderByDescending(g => g.Count()).FirstOrDefault();



            Console.WriteLine($"Super Passenger:" + superPassenger);
        }



        //00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000







    }
}

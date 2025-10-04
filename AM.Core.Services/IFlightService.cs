using AM.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public interface IFlightService 
    {
        IList<DateTime> GetFlightDates(string destination);
        IList<Flight> GetLongFlight();
        IList<Flight> GetDailyFlight();
        int GetLateFlight();
        void ShowUnusedPlane();
        void ShowGroupedFlights();

        void ShowFlightDetails(Flight flight);
        int GetLateFlightDetails();

        void ShowSuperPassenge();
        IList<Plane> GetSuperPlane();
        int GetFlight();
    }
}

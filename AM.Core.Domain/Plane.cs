using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Plane
    {
        public int Capacity { get; set; }
        public int PlaneID { get; set; }
        public DateTime ManufactureDate { get; set; }
        public PlaneType PlaneType { get; set; }

        public IList<Flight> Flights { get; set; }

        public Plane(PlaneType pt, int capacity, DateTime date)
        {
            Capacity = capacity;
            ManufactureDate = date;
            PlaneType = pt;
        }

        public Plane()
        {
        }

        public override string ToString()
        {

            return "PlaneId:" + PlaneID +
                "Capacity:" + Capacity +
                "ManufactureDate : " + ManufactureDate +
                "PlaneType: " + PlaneType;

        }


    }

}

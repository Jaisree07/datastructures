using System;

namespace RoutingApp.Models
{
    public class Route
    {
        public string Airline { get; set; }
        public string AirlineId { get; set; }
        public string SourceAirport { get; set; }
        public string SourceAirportId { get; set; }
        public string DestinationAirport { get; set; }
        public string DestinationAirportId { get; set; }
        public string Codeshare { get; set; }
        public int Stops { get; set; }         
        public string Equipment { get; set; }

        // Weight used by algorithms. Here we use stops as weight (non-negative).
        public double Weight => Stops;

        public override string ToString()
        {
            return $"{SourceAirportId} -> {DestinationAirportId} (airline={Airline}, stops={Stops})";
        }
    }
}

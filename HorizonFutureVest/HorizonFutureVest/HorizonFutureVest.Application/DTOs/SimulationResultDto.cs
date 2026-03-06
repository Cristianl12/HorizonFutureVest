using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorizonFutureVest.Application.DTOs
{
    public class SimulationResultDto
    {
        public int CountryId { get; set; }   // <-- nuevo
        public string CountryName { get; set; } = "";
        public int Year { get; set; }
        public decimal ReturnRate { get; set; }

        //  public List<(string Indicator, decimal Value, decimal Weight, bool HigherIsBetter)> Details { get; set; }
        //= new();
        public List<(string Indicator, decimal Value, decimal Weight, bool HigherIsBetter /*decimal Normalized*/)> Details { get; set; }
           = new();
    }

}

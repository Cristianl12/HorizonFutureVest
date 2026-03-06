using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorizonFutureVest.Domain.Entities
{
    public class CountryIndicator
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public Country Country { get; set; } = null!;
        public int MacroIndicatorId { get; set; }
        public MacroIndicator MacroIndicator { get; set; } = null!;
        public decimal Value { get; set; }
        public int Year { get; set; }
    }
}

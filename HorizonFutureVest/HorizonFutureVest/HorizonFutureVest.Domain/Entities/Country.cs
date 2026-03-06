using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorizonFutureVest.Domain.Entities
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string IsoCode { get; set; } = null!; // e.g. "US"
        public ICollection<CountryIndicator> Indicators { get; set; } = new List<CountryIndicator>();
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorizonFutureVest.Domain.Entities
{
    public class ReturnRateConfig
    {
        public int Id { get; set; }
        public decimal MinRate { get; set; } // ejemplo 2
        public decimal MaxRate { get; set; } // ejemplo 15
    }
}

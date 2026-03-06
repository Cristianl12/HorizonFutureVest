using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorizonFutureVest.Domain.Entities
{
    public class MacroIndicator
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Weight { get; set; } // peso entre 0 y 1
        public bool HigherIsBetter { get; set; } // "más alto mejor"

        // NUEVO: rangos esperados para normalizar
        public decimal MinExpected { get; set; } = 0;
        public decimal MaxExpected { get; set; } = 100;

       
    }
}


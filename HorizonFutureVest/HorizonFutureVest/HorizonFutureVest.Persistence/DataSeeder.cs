//using System;
//using System.Collections.Generic;
//using System.Linq;

using System.Text;
using System.Threading.Tasks;

using HorizonFutureVest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HorizonFutureVest.Persistence
{
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Countries.Any())
            {
                context.Countries.AddRange(
                    new Country { Name = "República Dominicana", IsoCode = "DO" },
                    new Country { Name = "Estados Unidos", IsoCode = "US" }
                );
            }

            if (!context.MacroIndicators.Any())
            {
                context.MacroIndicators.AddRange(
                    new MacroIndicator { Name = "PIB", Weight = 0.5m, HigherIsBetter = true, MinExpected = 0, MaxExpected = 200 },
                    new MacroIndicator { Name = "Deuda Externa", Weight = 0.3m, HigherIsBetter = false, MinExpected = 0, MaxExpected = 150 },
                    new MacroIndicator { Name = "Inflación", Weight = 0.2m, HigherIsBetter = false, MinExpected = 0, MaxExpected = 20 }
                );
            }

            if (!context.ReturnRateConfigs.Any())
            {
                context.ReturnRateConfigs.Add(new ReturnRateConfig
                {
                    MinRate = 2,
                    MaxRate = 15
                });
            }

            context.SaveChanges();
        }
    }
}

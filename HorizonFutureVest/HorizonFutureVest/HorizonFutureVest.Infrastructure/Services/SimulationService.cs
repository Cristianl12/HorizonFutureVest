using HorizonFutureVest.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HorizonFutureVest.Application.DTOs;

namespace HorizonFutureVest.Infrastructure.Services
{
    public class SimulationService
    {
        private readonly ApplicationDbContext _context;

        public SimulationService(ApplicationDbContext context)
        {
            _context = context;
        }

        
            private decimal Normalize(decimal value, decimal min, decimal max, bool higherIsBetter)
            {
                if (max == min) return 0.5m; // evita división por cero

                var normalized = (value - min) / (max - min);

                if (!higherIsBetter)
                    normalized = 1 - normalized;

                return Math.Clamp(normalized, 0, 1);
            }

            public async Task<decimal?> CalculateReturnRateAsync(int countryId, int year)
            {
                var indicators = await _context.CountryIndicators
                    .Include(ci => ci.MacroIndicator)
                    .Where(ci => ci.CountryId == countryId && ci.Year == year)
                    .ToListAsync();

                if (!indicators.Any()) return null;

                var config = await _context.ReturnRateConfigs.FirstOrDefaultAsync();
                if (config == null) return null;

                decimal weightedScore = 0;
                decimal totalWeight = indicators.Sum(i => i.MacroIndicator.Weight);

                foreach (var ci in indicators)
                {
                    decimal normalized = Normalize(
                        ci.Value,
                        ci.MacroIndicator.MinExpected,
                        ci.MacroIndicator.MaxExpected,
                        ci.MacroIndicator.HigherIsBetter
                    );

                    weightedScore += normalized * ci.MacroIndicator.Weight;
                }

                decimal scoreNormalized = weightedScore / totalWeight;

                decimal result = config.MinRate + (scoreNormalized * (config.MaxRate - config.MinRate));
                return Math.Clamp(result, config.MinRate, config.MaxRate);
            }

            public async Task<SimulationResultDto?> GetDetailedSimulationAsync(int countryId, int year)
            {
                var indicators = await _context.CountryIndicators
                    .Include(ci => ci.Country)
                    .Include(ci => ci.MacroIndicator)
                    .Where(ci => ci.CountryId == countryId && ci.Year == year)
                    .ToListAsync();

                if (!indicators.Any()) return null;

                var config = await _context.ReturnRateConfigs.FirstOrDefaultAsync();
                if (config == null) return null;

                decimal weightedScore = 0;
                decimal totalWeight = indicators.Sum(i => i.MacroIndicator.Weight);

                var details = new List<(string, decimal, decimal, bool)>();

                foreach (var ci in indicators)
                {
                    decimal normalized = Normalize(
                        ci.Value,
                        ci.MacroIndicator.MinExpected,
                        ci.MacroIndicator.MaxExpected,
                        ci.MacroIndicator.HigherIsBetter
                    );

                    weightedScore += normalized * ci.MacroIndicator.Weight;

                    details.Add((ci.MacroIndicator.Name, ci.Value, ci.MacroIndicator.Weight, ci.MacroIndicator.HigherIsBetter));
                }

                decimal scoreNormalized = weightedScore / totalWeight;
                decimal result = config.MinRate + (scoreNormalized * (config.MaxRate - config.MinRate));
                result = Math.Clamp(result, config.MinRate, config.MaxRate);

                return new SimulationResultDto
                {
                    CountryId = indicators.First().CountryId,  // <-- añado ahora esto
                    CountryName = indicators.First().Country.Name,
                    Year = year,
                    ReturnRate = result,
                    Details = details
                };
            }
        }
    }
       
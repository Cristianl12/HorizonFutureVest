using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace HorizonFutureVest.Application.DTOs
{
    public class CountryIndicatorDto
    {
        public int Id { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        public int MacroIndicatorId { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public decimal Value { get; set; }

        // Datos adicionales para mostrar en vistas
        public string CountryName { get; set; } = "";
        public string MacroIndicatorName { get; set; } = "";
    }
}


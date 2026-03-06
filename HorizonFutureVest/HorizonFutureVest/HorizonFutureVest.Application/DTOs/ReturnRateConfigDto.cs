using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace HorizonFutureVest.Application.DTOs
{
    public class ReturnRateConfigDto
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tasa mínima (%)")]
        public decimal MinRate { get; set; }

        [Required]
        [Display(Name = "Tasa máxima (%)")]
        public decimal MaxRate { get; set; }
    }
}


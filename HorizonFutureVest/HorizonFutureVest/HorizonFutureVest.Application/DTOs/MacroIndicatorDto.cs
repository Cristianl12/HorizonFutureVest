using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace HorizonFutureVest.Application.DTOs
{
    public class MacroIndicatorDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del indicador es obligatorio")]
        public string Name { get; set; } = null!;

        [Range(0, 1, ErrorMessage = "El peso debe estar entre 0 y 1")]
        public decimal Weight { get; set; }

        [Display(Name = "¿Un valor más alto es mejor?")]
        public bool HigherIsBetter { get; set; }

        
        [Required]
        [Display(Name = "Valor mínimo esperado")]
        public decimal MinExpected { get; set; }

        [Required]
        [Display(Name = "Valor máximo esperado")]
        public decimal MaxExpected { get; set; }
        
    }
}


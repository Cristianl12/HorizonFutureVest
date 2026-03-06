using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace HorizonFutureVest.Application.DTOs
{
    public class CountryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del país es obligatorio")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "El código ISO es obligatorio")]
        [StringLength(3, ErrorMessage = "El código ISO debe tener máximo 3 caracteres")]
        public string IsoCode { get; set; } = null!;
    }
}


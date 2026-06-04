using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInm.Domain.Dtos
{
	public class PropiedadDto
	{
		
			[Required(ErrorMessage = "El título es obligatorio")]
			public string Title { get; set; }

			[Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
			public decimal Price { get; set; }

			[RegularExpression("^(MXN|USD)$", ErrorMessage = "La moneda solo puede ser MXN o USD")]
			public string Currency { get; set; }
		
	}
}

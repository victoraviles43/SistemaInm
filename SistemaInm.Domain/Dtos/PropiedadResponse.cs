using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInm.Domain.Dtos
{
	public class PropiedadResponse
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public decimal Price { get; set; }
		public string Currency { get; set; }
		public bool IsActive { get; set; }
		
	}
}

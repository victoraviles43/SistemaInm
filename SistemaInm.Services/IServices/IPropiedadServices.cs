using SistemaInm.Domain;
using SistemaInm.Domain.Dtos;
using SistemaInm.Domain.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInm.Services.IServices
{
	public interface IPropiedadServices
	{
		//Pruebas
		Task<ResponseHelper> Crear(PropiedadDto model);
		Task<ResponseHelper> ObtenerPorId(Guid id);
		Task<ResponseHelper> ObtenerTodos(
			int page, int pageSize,
			decimal? minPrice, decimal? maxPrice,
			bool? isActive);
		Task<ResponseHelper> ActualizarEstado(Guid id, UpdateStatusRequest model);
	}
}

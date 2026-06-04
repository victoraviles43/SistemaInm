using SistemaInm.Domain;
using SistemaInm.Domain.Dtos;
using SistemaInm.Domain.Util;
using SistemaInm.Repository;
using SistemaInm.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SistemaInm.Domain.Dtos.PropiedadDto;

namespace SistemaInm.Services.Service
{
	public class PropiedadService : IPropiedadServices
	{
		private readonly PropiedadRepository _propertyRepository;

		public PropiedadService(PropiedadRepository propertyRepository)
		{
			_propertyRepository = propertyRepository;
		}

		public async Task<ResponseHelper> Crear(PropiedadDto model)
		{
			ResponseHelper response = new ResponseHelper();
			try
			{
				

				
				var property = new Property
				{
					Id = Guid.NewGuid(),
					Title = model.Title.ToUpper(),
					Price = model.Price,
					Currency = model.Currency.ToUpper(),
					IsActive = true,
					
				};

				if (await _propertyRepository.Crear(property) > 0)
				{
					// mapeo
					response.Success = true;
					response.Message = "Propiedad creada con éxito";
					response.Data = new PropiedadResponse
					{
						Id = property.Id,
						Title = property.Title,
						Price = property.Price,
						Currency = property.Currency,
						IsActive = property.IsActive,
						
					};
				}
				else
				{
					response.Success = false;
					response.Message = "No se pudo crear la propiedad";
				}
			}
			catch (Exception)
			{
				response.Success = false;
				response.Message = "Error al crear la propiedad, favor de verificar";
			}
			return response;
		}

		public async Task<ResponseHelper> ObtenerPorId(Guid id)
		{
			ResponseHelper response = new ResponseHelper();
			try
			{
				var property = await _propertyRepository.ObtenerPorId(id);
				if (property is null)
				{
					response.Success = false;
					response.Message = "Propiedad no encontrada";
					return response;
				}

				response.Success = true;
				response.Message = "Propiedad encontrada";
				response.Data = new PropiedadResponse
				{
					Id = property.Id,
					Title = property.Title,
					Price = property.Price,
					Currency = property.Currency,
					IsActive = property.IsActive,
					
				};
			}
			catch (Exception)
			{
				response.Success = false;
				response.Message = "Error al obtener la propiedad, favor de verificar";
			}
			return response;
		}

		public async Task<ResponseHelper> ObtenerTodos(
			int page, int pageSize,
			decimal? minPrice, decimal? maxPrice,
			bool? isActive)
		{
			ResponseHelper response = new ResponseHelper();
			try
			{
				if (page < 1 || pageSize < 1)
				{
					response.Success = false;
					response.Message = "page y pageSize deben ser mayores a 0";
					return response;
				}

				var items = await _propertyRepository.ObtenerTodos(
					page, pageSize, minPrice, maxPrice, isActive);

				var total = await _propertyRepository.ObtenerTotal(
					minPrice, maxPrice, isActive);

				response.Success = true;
				response.Message = "Consulta exitosa";
				response.Data = new
				{
					Items = items.Select(p => new PropiedadResponse
					{
						Id = p.Id,
						Title = p.Title,
						Price = p.Price,
						Currency = p.Currency,
						IsActive = p.IsActive,
						
					}),
					Total = total,
					Page = page,
					PageSize = pageSize
				};
			}
			catch (Exception)
			{
				response.Success = false;
				response.Message = "Error al obtener las propiedades, favor de verificar";
			}
			return response;
		}

		public async Task<ResponseHelper> ActualizarEstado(Guid id, UpdateStatusRequest model)
		{
			ResponseHelper response = new ResponseHelper();
			try
			{
				var property = await _propertyRepository.ObtenerPorId(id);
				if (property is null)
				{
					response.Success = false;
					response.Message = "Propiedad no encontrada";
					return response;
				}

				if (await _propertyRepository.ActualizarEstado(id, model.IsActive) > 0)
				{
					response.Success = true;
					response.Message = model.IsActive
						? "Propiedad activada con éxito"
						: "Propiedad desactivada con éxito";
					response.Data = await _propertyRepository.ObtenerPorId(id);
				}
				else
				{
					response.Success = false;
					response.Message = "No se pudo actualizar el estado";
				}
			}
			catch (Exception)
			{
				response.Success = false;
				response.Message = "Error al actualizar el estado, favor de verificar";
			}
			return response;
		}
	}
}

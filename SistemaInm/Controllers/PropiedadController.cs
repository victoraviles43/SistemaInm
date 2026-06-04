using Microsoft.AspNetCore.Mvc;
using SistemaInm.Domain;
using SistemaInm.Domain.Dtos;
using SistemaInm.Domain.Util;
using SistemaInm.Services.IServices;
using static SistemaInm.Domain.Dtos.PropiedadDto;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SistemaInm.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PropiedadController : ControllerBase
	{
		private readonly IPropiedadServices _propertyServices;

		public PropiedadController(IPropiedadServices propertyServices)
		{
			_propertyServices = propertyServices;
		}

		[HttpPost]
		[Route("Crear")]
		public async Task<IActionResult> Crear([FromBody] PropiedadDto model)
		{
			var response = new ResponseHelper();
			try
			{
				response = await _propertyServices.Crear(model);
				if (!response.Success)
					return BadRequest(response);

				return Created("", response);         // 201
			}
			catch (Exception)
			{
				return BadRequest(response);
			}
		}

		[HttpGet]
		[Route("ObtenerPorId/{id}")]
		public async Task<IActionResult> ObtenerPorId(Guid id)
		{
			var response = new ResponseHelper();
			try
			{
				response = await _propertyServices.ObtenerPorId(id);
				if (!response.Success)
					return NotFound(response);        // 404

				return Ok(response);                  // 200
			}
			catch (Exception)
			{
				return BadRequest(response);
			}
		}

		[HttpGet]
		[Route("ObtenerTodos")]
		public async Task<IActionResult> ObtenerTodos(
			[FromQuery] int page = 1,
			[FromQuery] int pageSize = 10,
			[FromQuery] decimal? minPrice = null,
			[FromQuery] decimal? maxPrice = null,
			[FromQuery] bool? isActive = null)
		{
			var response = new ResponseHelper();
			try
			{
				response = await _propertyServices.ObtenerTodos(
					page, pageSize, minPrice, maxPrice, isActive);

				if (!response.Success)
					return BadRequest(response);      // 400

				return Ok(response);                  // 200
			}
			catch (Exception)
			{
				return BadRequest(response);
			}
		}

		[HttpPatch]
		[Route("ActualizarEstado/{id}")]
		public async Task<IActionResult> ActualizarEstado(
			Guid id, [FromBody] UpdateStatusRequest model)
		{
			var response = new ResponseHelper();
			try
			{
				response = await _propertyServices.ActualizarEstado(id, model);
				if (!response.Success)
					return NotFound(response);        // 404

				return Ok(response);                  // 200
			}
			catch (Exception)
			{
				return BadRequest(response);
			}
		}
	}
}

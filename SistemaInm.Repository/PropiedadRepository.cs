using SistemaInm.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaInm.Repository
{
	public class PropiedadRepository
	{
		private static readonly List<Property> _properties = new();

		public async Task<int> Crear(Property property)
		{
			_properties.Add(property);
			return await Task.FromResult(1);
		}

		public async Task<Property?> ObtenerPorId(Guid id)
		{
			return await Task.FromResult(
				_properties.FirstOrDefault(p => p.Id == id));
		}

		public async Task<List<Property>> ObtenerTodos(
			int page, int pageSize,
			decimal? minPrice, decimal? maxPrice,
			bool? isActive)
		{
			var query = _properties.AsQueryable();

			if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice);
			if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice);
			if (isActive.HasValue) query = query.Where(p => p.IsActive == isActive);

			return await Task.FromResult(
				query.Skip((page - 1) * pageSize).Take(pageSize).ToList());
		}

		public async Task<int> ObtenerTotal(
			decimal? minPrice, decimal? maxPrice, bool? isActive)
		{
			var query = _properties.AsQueryable();

			if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice);
			if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice);
			if (isActive.HasValue) query = query.Where(p => p.IsActive == isActive);

			return await Task.FromResult(query.Count());
		}

		public async Task<int> ActualizarEstado(Guid id, bool isActive)
		{
			var property = _properties.FirstOrDefault(p => p.Id == id);
			if (property is null) return await Task.FromResult(0);

			property.IsActive = isActive;
			return await Task.FromResult(1);
		}

		
	}
}

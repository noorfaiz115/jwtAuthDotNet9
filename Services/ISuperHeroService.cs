using jwtAuthDotNet9.Models;

namespace jwtAuthDotNet9.Services
{
	public interface ISuperHeroService
	{
		Task<IEnumerable<SuperHeroDto>> GetAllSuperHeroAsync();
		Task<SuperHeroDto> GetByIdSuperHeroAsync(int id);	
		Task<SuperHeroDto> CreateAsync(SuperHeroDto dto);
		Task<SuperHeroDto> UpdateAsync(int id, SuperHeroDto dto);
		Task<SuperHeroDto> DeleteAsync(int id);
	}
}

using AutoMapper;
using jwtAuthDotNet9.Data;
using jwtAuthDotNet9.Entities;
using jwtAuthDotNet9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace jwtAuthDotNet9.Services
{
	public class SuperHeroService : ISuperHeroService
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;
		public SuperHeroService(AppDbContext context, IMapper mapper)
		{
			this._context = context;
			this._mapper = mapper;
		}
		public async Task<SuperHeroDto> CreateAsync(SuperHeroDto dto)
		{
			var superHero = _mapper.Map<SuperHero>(dto);
			await _context.SuperHeroes.AddAsync(superHero);
			await _context.SaveChangesAsync();
			return _mapper.Map<SuperHeroDto>(superHero);
			
		}

		public async Task<SuperHeroDto> DeleteAsync(int id)
		{
			var hero = await _context.SuperHeroes.FindAsync(id);
			if (hero == null)
			{
				return null;
			}
			_context.SuperHeroes.Remove(hero);
			await _context.SaveChangesAsync();
			 return _mapper.Map<SuperHeroDto>(hero);
			
		}
		
		public async Task<IEnumerable<SuperHeroDto>> GetAllSuperHeroAsync()
		{
			// Await the Task<List<SuperHero>> before calling Select
			var heroes = await _context.SuperHeroes.ToListAsync();
			

			var heroesDto =_mapper.Map<IEnumerable<SuperHeroDto>>(heroes);

			return heroesDto;
		}

		public async Task<SuperHeroDto> GetByIdSuperHeroAsync(int id)
		{
			var hero =await  _context.SuperHeroes.FirstOrDefaultAsync(s => s.Id == id);
			if (hero == null)
			{
				return null;
			}
			var heroDto =_mapper.Map<SuperHeroDto>(hero);
			return heroDto;
		}

		public async Task<SuperHeroDto> UpdateAsync(int id, SuperHeroDto dto)
		{
			var hero =await _context.SuperHeroes.FindAsync(id);
			if (hero == null)
			{
				return null;
			}
			_mapper.Map(dto , hero);
			_context.SuperHeroes.Update(hero);
			await _context.SaveChangesAsync();
			return _mapper.Map<SuperHeroDto>(hero);

		}
	}
}

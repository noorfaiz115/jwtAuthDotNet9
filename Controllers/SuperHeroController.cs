using AutoMapper;
using jwtAuthDotNet9.Data;
using jwtAuthDotNet9.Models;
using jwtAuthDotNet9.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace jwtAuthDotNet9.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SuperHeroController : ControllerBase
	{
		private readonly ISuperHeroService _superHeroService;
		
		public SuperHeroController(ISuperHeroService superHeroService)
		{
			this._superHeroService = superHeroService;
			
		}
		[HttpGet]
		[Authorize(Roles ="Admin,Users")]
		public async Task<ActionResult<IEnumerable<SuperHeroDto>>> GetAllSuperHeroAsync()
		{
			var heroes = await _superHeroService.GetAllSuperHeroAsync();
			return Ok(heroes);
		}
		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Users")]
		public async Task<ActionResult<SuperHeroDto>> GetByIdSuperHero(int id)
		{
			var hero = await _superHeroService.GetByIdSuperHeroAsync(id);
			return Ok(hero);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<ActionResult<SuperHeroDto>> CreateAsync([FromBody] SuperHeroDto dto)
		{
			var createdHero = await _superHeroService.CreateAsync(dto);
			return CreatedAtAction(nameof(GetByIdSuperHero),new { id = createdHero.Id} , createdHero);
		}



		[HttpPut("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<ActionResult> UpdateAsync(int id, [FromBody] SuperHeroDto dto)
		{
			var updatedHero = await  _superHeroService.UpdateAsync(id, dto);
			if(updatedHero == null)
			{
				return BadRequest("Not Update ");
			}
			return Ok(updatedHero);
		}


		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> DeleteAsync (int id)
		{
			var deletedHero =await _superHeroService.DeleteAsync(id);
			if(deletedHero == null)
				return NotFound();
			return Ok(deletedHero);
		}

	}
}

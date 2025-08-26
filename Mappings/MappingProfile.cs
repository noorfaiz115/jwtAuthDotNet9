using AutoMapper;
using jwtAuthDotNet9.Entities;
using jwtAuthDotNet9.Models;

namespace jwtAuthDotNet9.Mappings
{
	public class MappingProfile :Profile
	{
		public MappingProfile()
		{
			CreateMap<SuperHero , SuperHeroDto>();
			CreateMap<SuperHeroDto , SuperHero>();
		}
	}
}

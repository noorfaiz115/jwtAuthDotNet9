using jwtAuthDotNet9.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace jwtAuthDotNet9.Data
{
	public class AppDbContext :DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) :base(options) 
		{
			
		}

		public DbSet<User> Users { get; set; }
		public DbSet<SuperHero> SuperHeroes { get; set; }


	}
}

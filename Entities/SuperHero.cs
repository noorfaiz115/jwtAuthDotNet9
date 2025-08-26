using System.ComponentModel.DataAnnotations;

namespace jwtAuthDotNet9.Entities
{
	public class SuperHero
	{
		[Key]
		public int Id { get; set; }

		public string FirstName { get; set; } = string.Empty;

		public string LastName { get; set; } = string.Empty;

		public int Age { get; set; }

		public string Location { get; set; } = string.Empty;

		public string  Powers { get; set; } = string.Empty ;
	}
}

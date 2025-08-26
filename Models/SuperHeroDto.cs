namespace jwtAuthDotNet9.Models
{
	public class SuperHeroDto
	{
		public int Id { get; set; }

		public string FirstName { get; set; } = string.Empty;

		public string LastName { get; set; } = string.Empty;

		public int Age { get; set; }

		public string Location { get; set; } = string.Empty;

		public string Powers { get; set; } = string.Empty;
	}
}

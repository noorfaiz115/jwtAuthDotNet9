using jwtAuthDotNet9.Entities;
using jwtAuthDotNet9.Models;

namespace jwtAuthDotNet9.Services
{
	public interface IAuthService
	{
		Task<User?> RegisterAsync(UserDto request);
		Task<string?> LoginAsync(UserDto request);
	}
}
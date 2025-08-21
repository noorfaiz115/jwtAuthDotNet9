using jwtAuthDotNet9.Data;
using jwtAuthDotNet9.Entities;
using jwtAuthDotNet9.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace jwtAuthDotNet9.Services
{
	public class AuthService : IAuthService
	{
		private readonly IConfiguration _configuration;
		private readonly AppDbContext _context;
		public AuthService(IConfiguration configuration , AppDbContext context)
		{
			_configuration = configuration;
			_context = context;
		}
		

		
		public async Task<User?> RegisterAsync(UserDto request)
		{
			//First check user is exist or not 
			if (await _context.Users.AnyAsync(u => u.Username == request.Username))
				return null;
			var user = new User();

			var hasedPassword = new PasswordHasher<User>().HashPassword(user, request.Password);

			user.Username = request.Username;
			user.PasswordHash = hasedPassword;

			await _context.Users.AddAsync(user);
			await _context.SaveChangesAsync();

			return user;
		}
		
		public async Task<string?> LoginAsync(UserDto request)
		{
			var user =await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
			if (user is null)
			{
				return null;
			}
			if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
			{
				return null;
			}

			var token = CreateToken(user);

			

			return token;
		}

		private string CreateToken(User user)
		{
			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.Name,user.Username),
				new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
				new Claim(ClaimTypes.Role,user.Roles)
			};

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));

			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
			var tokenDescripter = new JwtSecurityToken(
				issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
				audience: _configuration.GetValue<string>("AppSettings:Audience"),
				claims: claims,
				expires: DateTime.UtcNow.AddDays(1),
				signingCredentials: creds
			);
			return new JwtSecurityTokenHandler().WriteToken(tokenDescripter);
		}
	}
}


using jwtAuthDotNet9.Entities;
using jwtAuthDotNet9.Models;
using jwtAuthDotNet9.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace jwtAuthDotNet9.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		IAuthService _authService;
		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}
		

		[HttpPost("Register")]
		public async Task<ActionResult<User?>> Register(UserDto request)
		{
			var user =await  _authService.RegisterAsync(request);
			if (user == null)
			{
				return BadRequest("User?password not found");
			}

			return Ok(user);
		}
		[HttpPost("Login")]
		public async Task<ActionResult<User?>> Login(UserDto request)
		{
			

			var token = await _authService.LoginAsync(request);
			if (token == null)
			{
				return BadRequest("Username/ password is incorrect");
			}
			return Ok(token);
		}
		[HttpGet("Auth-endpoint")]
		[Authorize]
		public ActionResult AuthCheck()
		{
			return Ok();
		}
		[HttpGet("Admin-endpoint")]
		[Authorize(Roles ="Admin")]
		public ActionResult AdminCheck()
		{
			return Ok();
		}
	}
}

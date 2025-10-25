using System;
using System.Security.Claims;

using wawapi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using wawapi.Serveries.UserService;

namespace wawapi.Controllers
{
	public class UsersController :Controller
	{
		private readonly IUserService? _service;

		public UsersController(IUserService service) {
			_service = service;
		
		}

		[HttpPost("check-username")]
		public async Task<Object> IsUserRegistered([FromForm]string UserName,[FromForm]string role)
		{
			var result = await _service!.IsUserRegistered(UserName);
			return Ok(result);
		}

		[HttpPost("signup")]
		public async Task<ActionResult> Register([FromForm] UserForRegister userForRegister)
		{
			dynamic result = await _service!.Register(userForRegister);
            // if (result.status == false)
            // {
			// 	return BadRequest(result);
            // }
			return Ok(result);
		}

		[HttpPost("user-login")]
		public async Task<IActionResult> LoginUser([FromForm] UserForLogin userForLogin)
		{
			dynamic result = await _service!.LoginUser(userForLogin);
			if (result.status == false)
			{
				return Unauthorized();
			}
			return Ok(result);
		}

		[Authorize(Roles ="customer,driver,store")]
		[HttpPost("update-user")]
		public async Task<ActionResult> UpdateUser([FromForm] UserForUpdate userForUpdate)
		{
			var result = await _service!.UpdateUser(userForUpdate);
			return Ok(result);
		}

		// [Authorize(Roles = "user")]
		[HttpGet("get-user")]
		public async Task<ActionResult> GetUser([FromQuery] string UserId)
		{
			var user = await _service!.GetUser(UserId);
			return Ok(user);
		}


       	[HttpPut("update-device-token")]
		public async Task<ActionResult> UpdateDeviceToken([FromForm] string Token,[FromForm]  string UserId)
		{
			var result = await _service!.UpdateDeviceToken(Token,UserId);
			return Ok(result);
		}

		[HttpPost("admin-signup")]
		public async Task<ActionResult> RegisterAdmin([FromForm] UserForRegister userForRegister)
		{
			dynamic result = await _service!.RegisterAdmin(userForRegister);
			if (result.status == true)
			{
				return BadRequest(result);
			}
			return Ok(result);
		}


		[HttpPost("admin-login")]
		public async Task<IActionResult> LoginAdmin([FromForm] AdminForLoginRequest adminForLogin)
		{
			dynamic result = await _service!.LoginAdmin(adminForLogin);
            if (result.GetType() == typeof(bool) && (bool)result == false)
            {
				return Unauthorized();
            }
			return Ok(result);
		}
		[HttpPost("delete-accounte")]
		public async Task<IActionResult> Delete([FromForm] string userId)	{
		    
			return Ok(await _service!.DeleteAccount(userId));
		}

		[Authorize]
		[HttpDelete("delete-account")]
		public async Task<ActionResult> DeleteAccount()
		{
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			var result = await _service!.DeleteAccount(userId);
			return Ok(new { status = true, data = result });
		}
	}
	}
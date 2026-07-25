using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Auth;
using CarRental.Models.Responses;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarRental.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult>Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Validation Failed.",
                    Data = ModelState
                });
            }
            var result = await _authService.RegisterAsync(dto);
            if (!result)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Registration Failed. Email may already Exist."
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "User Registered Successfully."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Validation failed.",
                    Data = ModelState
                });
            }

            var response = await _authService.LoginAsync(dto);

            if (response == null)
            {
                return Unauthorized(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid Email or Password."
                });
            }
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Login Successful.",
                Data = response
            });
        }
        //[Authorize]
        //[HttpGet("me")]
        //public IActionResult Me()
        //{
        //    return Ok(new
        //    {
        //        IsAuthenticated = User.Identity?.IsAuthenticated,
        //        AuthenticationType = User.Identity?.AuthenticationType,
        //        UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
        //        Email = User.FindFirst(ClaimTypes.Email)?.Value
        //    });
        //}
        //[HttpGet("schemes")]
        //public IActionResult Schemes([FromServices] IAuthenticationSchemeProvider provider)
        //{
        //    var authenticate = provider.GetDefaultAuthenticateSchemeAsync().Result;
        //    var challenge = provider.GetDefaultChallengeSchemeAsync().Result;

        //    return Ok(new
        //    {
        //        AuthenticateScheme = authenticate?.Name,
        //        ChallengeScheme = challenge?.Name
        //    });
        //}
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.DTOs;

namespace Alex_Home_Food.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var user = await _authService.AuthenticateAsync(request.Email, request.Password);

                if (user == null)
                {
                    return Unauthorized("Invalid email or password");
                }

                _logger.LogInformation($"User {request.Email} logged in successfully");
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login");
                return StatusCode(500, "An error occurred during login");
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userDto = new UserDto
                {
                    Name = request.Name,
                    Email = request.Email,
                    Password = request.Password
                };

                await _authService.RegisterAsync(userDto);

                _logger.LogInformation($"User {request.Email} registered successfully");
                return Ok(new { message = "Registration successful" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during registration");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("profile")]
        [Authorize] // This endpoint requires authentication
        public ActionResult<object> GetProfile()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
                var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();

                return Ok(new
                {
                    Id = userId,
                    Name = userName,
                    Email = userEmail,
                    Roles = userRoles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user profile");
                return StatusCode(500, "An error occurred while getting user profile");
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public ActionResult Logout()
        {
            // Since we're using JWT, there's no server-side session to invalidate
            // The client should remove the token from storage
            _logger.LogInformation("User logged out");
            return Ok(new { message = "Logout successful" });
        }
    }
}

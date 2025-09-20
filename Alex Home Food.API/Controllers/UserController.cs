using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.DTOs;
using System.Security.Claims;

namespace Alex_Home_Food.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All user operations require authentication
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")] // Only admins can get all users
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all users");
                return StatusCode(500, "An error occurred while retrieving users");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                // Check if the current user is accessing their own profile or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own profile");
                    }
                }

                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with ID {UserId}", id);
                return StatusCode(500, "An error occurred while retrieving the user");
            }
        }

        [HttpGet("profile")]
        public async Task<ActionResult<UserDto>> GetMyProfile()
        {
            try
            {
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var user = await _userService.GetUserByIdAsync(currentUserId);
                if (user == null)
                {
                    return NotFound("User profile not found");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting current user profile");
                return StatusCode(500, "An error occurred while retrieving your profile");
            }
        }

        [HttpGet("email/{email}")]
        [Authorize(Roles = "Admin")] // Only admins can search by email
        public async Task<ActionResult<UserDto>> GetUserByEmail(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest("Email cannot be empty");
                }

                var user = await _userService.GetUserByEmailAsync(email);
                if (user == null)
                {
                    return NotFound($"User with email {email} not found");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with email {Email}", email);
                return StatusCode(500, "An error occurred while retrieving the user");
            }
        }

        [HttpGet("{id}/addresses")]
        public async Task<ActionResult<UserDto>> GetUserWithAddresses(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                // Check if the current user is accessing their own data or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own data");
                    }
                }

                var user = await _userService.GetUserWithAddressesAsync(id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with addresses for ID {UserId}", id);
                return StatusCode(500, "An error occurred while retrieving user with addresses");
            }
        }

        [HttpGet("{id}/roles")]
        public async Task<ActionResult<UserDto>> GetUserWithRoles(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                // Check if the current user is accessing their own data or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own data");
                    }
                }

                var user = await _userService.GetUserWithRolesAsync(id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user with roles for ID {UserId}", id);
                return StatusCode(500, "An error occurred while retrieving user with roles");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // Only admins can create users directly
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] UserDto userDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (await _userService.IsEmailExistsAsync(userDto.Email))
                {
                    return Conflict("A user with this email already exists");
                }

                var createdUser = await _userService.CreateUserAsync(userDto);
                return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user");
                return StatusCode(500, "An error occurred while creating the user");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UserDto userDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != userDto.Id)
                {
                    return BadRequest("User ID in URL does not match user ID in body");
                }

                // Check if the current user is updating their own profile or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only update your own profile");
                    }
                }

                var updatedUser = await _userService.UpdateUserAsync(userDto);
                if (updatedUser == null)
                {
                    return NotFound($"User with ID {id} not found");
                }

                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user with ID {UserId}", id);
                return StatusCode(500, "An error occurred while updating the user");
            }
        }

        [HttpPut("profile")]
        public async Task<ActionResult<UserDto>> UpdateMyProfile([FromBody] UserDto userDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                userDto.Id = currentUserId; // Ensure user can only update their own profile

                var updatedUser = await _userService.UpdateUserAsync(userDto);
                if (updatedUser == null)
                {
                    return NotFound("User profile not found");
                }

                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating current user profile");
                return StatusCode(500, "An error occurred while updating your profile");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only admins can delete users
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                var result = await _userService.DeleteUserAsync(id);
                if (!result)
                {
                    return NotFound($"User with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user with ID {UserId}", id);
                return StatusCode(500, "An error occurred while deleting the user");
            }
        }

        [HttpGet("email-exists/{email}")]
        [AllowAnonymous] // Allow anonymous access for registration validation
        public async Task<ActionResult<bool>> CheckEmailExists(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest("Email cannot be empty");
                }

                var exists = await _userService.IsEmailExistsAsync(email);
                return Ok(new { exists });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking if email exists: {Email}", email);
                return StatusCode(500, "An error occurred while checking email availability");
            }
        }
    }
}
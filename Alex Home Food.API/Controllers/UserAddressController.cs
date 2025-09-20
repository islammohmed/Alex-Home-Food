using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.DTOs;
using System.Security.Claims;

namespace Alex_Home_Food.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All address operations require authentication
    public class UserAddressController : ControllerBase
    {
        private readonly IUserAddressService _userAddressService;
        private readonly ILogger<UserAddressController> _logger;

        public UserAddressController(IUserAddressService userAddressService, ILogger<UserAddressController> logger)
        {
            _userAddressService = userAddressService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")] // Only admins can get all addresses
        public async Task<ActionResult<IEnumerable<UserAddressDto>>> GetAllAddresses()
        {
            try
            {
                var addresses = await _userAddressService.GetAllAddressesAsync();
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all addresses");
                return StatusCode(500, "An error occurred while retrieving addresses");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserAddressDto>> GetAddressById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid address ID");
                }

                var address = await _userAddressService.GetAddressByIdAsync(id);
                if (address == null)
                {
                    return NotFound($"Address with ID {id} not found");
                }

                // Check if the current user owns this address or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != address.UserId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own addresses");
                    }
                }

                return Ok(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting address with ID {AddressId}", id);
                return StatusCode(500, "An error occurred while retrieving the address");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<UserAddressDto>>> GetAddressesByUserId(int userId)
        {
            try
            {
                if (userId <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                // Check if the current user is accessing their own addresses or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != userId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own addresses");
                    }
                }

                var addresses = await _userAddressService.GetAddressesByUserIdAsync(userId);
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting addresses for user {UserId}", userId);
                return StatusCode(500, "An error occurred while retrieving user addresses");
            }
        }

        [HttpGet("my-addresses")]
        public async Task<ActionResult<IEnumerable<UserAddressDto>>> GetMyAddresses()
        {
            try
            {
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var addresses = await _userAddressService.GetAddressesByUserIdAsync(currentUserId);
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting current user addresses");
                return StatusCode(500, "An error occurred while retrieving your addresses");
            }
        }

        [HttpGet("user/{userId}/primary")]
        public async Task<ActionResult<UserAddressDto>> GetPrimaryAddressByUserId(int userId)
        {
            try
            {
                if (userId <= 0)
                {
                    return BadRequest("Invalid user ID");
                }

                // Check if the current user is accessing their own primary address or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != userId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only access your own primary address");
                    }
                }

                var address = await _userAddressService.GetPrimaryAddressByUserIdAsync(userId);
                if (address == null)
                {
                    return NotFound($"No primary address found for user {userId}");
                }

                return Ok(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting primary address for user {UserId}", userId);
                return StatusCode(500, "An error occurred while retrieving the primary address");
            }
        }

        [HttpGet("my-primary-address")]
        public async Task<ActionResult<UserAddressDto>> GetMyPrimaryAddress()
        {
            try
            {
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var address = await _userAddressService.GetPrimaryAddressByUserIdAsync(currentUserId);
                if (address == null)
                {
                    return NotFound("No primary address found");
                }

                return Ok(address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting current user primary address");
                return StatusCode(500, "An error occurred while retrieving your primary address");
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserAddressDto>> CreateAddress([FromBody] UserAddressDto addressDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Set the user ID from the current authenticated user
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                addressDto.UserId = currentUserId;

                var createdAddress = await _userAddressService.CreateAddressAsync(addressDto);
                return CreatedAtAction(nameof(GetAddressById), new { id = createdAddress.Id }, createdAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating address");
                return StatusCode(500, "An error occurred while creating the address");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserAddressDto>> UpdateAddress(int id, [FromBody] UserAddressDto addressDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid address ID");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != addressDto.Id)
                {
                    return BadRequest("Address ID in URL does not match address ID in body");
                }

                // Check if the current user owns this address or is an admin
                var currentAddress = await _userAddressService.GetAddressByIdAsync(id);
                if (currentAddress == null)
                {
                    return NotFound($"Address with ID {id} not found");
                }

                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != currentAddress.UserId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only update your own addresses");
                    }
                }

                var updatedAddress = await _userAddressService.UpdateAddressAsync(addressDto);
                if (updatedAddress == null)
                {
                    return NotFound($"Address with ID {id} not found");
                }

                return Ok(updatedAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating address with ID {AddressId}", id);
                return StatusCode(500, "An error occurred while updating the address");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAddress(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid address ID");
                }

                // Check if the current user owns this address or is an admin
                var address = await _userAddressService.GetAddressByIdAsync(id);
                if (address == null)
                {
                    return NotFound($"Address with ID {id} not found");
                }

                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != address.UserId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only delete your own addresses");
                    }
                }

                var result = await _userAddressService.DeleteAddressAsync(id);
                if (!result)
                {
                    return NotFound($"Address with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting address with ID {AddressId}", id);
                return StatusCode(500, "An error occurred while deleting the address");
            }
        }

        [HttpPatch("user/{userId}/primary/{addressId}")]
        public async Task<ActionResult> SetPrimaryAddress(int userId, int addressId)
        {
            try
            {
                if (userId <= 0 || addressId <= 0)
                {
                    return BadRequest("Invalid user ID or address ID");
                }

                // Check if the current user is setting their own primary address or is an admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != userId.ToString())
                {
                    var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (!userRoles.Contains("Admin"))
                    {
                        return Forbid("You can only set your own primary address");
                    }
                }

                var result = await _userAddressService.SetPrimaryAddressAsync(userId, addressId);
                if (!result)
                {
                    return NotFound("Address not found or does not belong to the specified user");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while setting primary address {AddressId} for user {UserId}", addressId, userId);
                return StatusCode(500, "An error occurred while setting the primary address");
            }
        }

        [HttpPatch("my-primary-address/{addressId}")]
        public async Task<ActionResult> SetMyPrimaryAddress(int addressId)
        {
            try
            {
                if (addressId <= 0)
                {
                    return BadRequest("Invalid address ID");
                }

                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(currentUserIdClaim, out int currentUserId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var result = await _userAddressService.SetPrimaryAddressAsync(currentUserId, addressId);
                if (!result)
                {
                    return NotFound("Address not found or does not belong to you");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while setting primary address {AddressId} for current user", addressId);
                return StatusCode(500, "An error occurred while setting your primary address");
            }
        }
    }
}
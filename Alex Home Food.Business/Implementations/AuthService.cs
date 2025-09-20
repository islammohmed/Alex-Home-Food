using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.Data.UnitOfWork;
using Alex_Home_Food.DTOs;
using Alex_Home_Food.Entity.User;

namespace Alex_Home_Food.Business.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<UserDto?> AuthenticateAsync(string email, string password)
        {
            try
            {
                // Get user by email first
                var user = await _unitOfWork.Users.GetUserByEmailAsync(email);
                if (user == null)
                {
                    return null; // User not found
                }

                // Verify password
                if (!VerifyPassword(password, user.Password))
                {
                    return null; // Invalid password
                }

                // Get user with roles for token generation
                var userWithRoles = await _unitOfWork.Users.GetUserWithRolesAsync(user.Id);
                
                // Create user DTO with token
                var userDto = MapToUserDto(userWithRoles ?? user);
                userDto.Token = GenerateJwtToken(userWithRoles ?? user);

                return userDto;
            }
            catch (Exception ex)
            {
                // Log error in production
                throw new Exception($"Authentication failed: {ex.Message}");
            }
        }

        public async Task RegisterAsync(UserDto userDto)
        {
            try
            {
                // Check if email already exists
                if (await _unitOfWork.Users.IsEmailExistsAsync(userDto.Email))
                {
                    throw new Exception("Email already exists");
                }

                // Hash password
                var hashedPassword = HashPassword(userDto.Password);

                // Create user entity
                var user = new User
                {
                    Name = userDto.Name,
                    Email = userDto.Email,
                    Password = hashedPassword
                };

                // Add user
                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // Assign default role (optional) - simplified for now
                // In a more complex scenario, you would handle UserUserRole creation here
            }
            catch (Exception ex)
            {
                throw new Exception($"Registration failed: {ex.Message}");
            }
        }

        private bool VerifyPassword(string password, string? hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword))
                return false;

            // Use BCrypt.Net-Next to verify password
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        private string HashPassword(string password)
        {
            // Use BCrypt.Net-Next to hash password
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private string GenerateJwtToken(User user)
        {
            var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not found");
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Name ?? string.Empty),
                new(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            // Add role claims
            if (user.UserRoles != null)
            {
                foreach (var userRole in user.UserRoles)
                {
                    if (userRole.UserRole?.RoleName != null)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, userRole.UserRole.RoleName));
                    }
                }
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddHours(24), // Token expires in 24 hours
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static UserDto MapToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Password = string.Empty, // Never return password
                Roles = user.UserRoles?.Select(ur => ur.UserRole?.RoleName ?? string.Empty).ToList()
            };
        }
    }
}
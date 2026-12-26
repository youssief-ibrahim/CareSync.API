using CareSync.Application.Common;
using CareSync.Application.Common.CareSync.Application.Common.CareSync.Application.Common;
using CareSync.Application.DTOs.Auth;
using CareSync.Application.IServices;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Patients;
using CareSync.Domain.Entities.user;
using CareSync.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CareSync.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;
        private readonly IUnitOfWork unitOfWork;

        public AuthService( UserManager<ApplicationUser> userManager,IConfiguration configuration,IUnitOfWork unitOfWork)
        {
            this.userManager = userManager;
            this.configuration = configuration;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<AuthDto>> RegisterAsync(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                Email = dto.Email,
                FullName = dto.FullName,
                UserName = dto.Email.Split('@')[0]
            };

            var identityResult = await userManager.CreateAsync(user, dto.Password);

            if (!identityResult.Succeeded)
            {
                if (identityResult.Errors.Any(e => e.Code == "DuplicateEmail" ||e.Code == "DuplicateUserName"))
                {
                   return Result<AuthDto>.Failure("Email is already registered.", ErrorType.Conflict);
                }
                return Result<AuthDto>.Failure( string.Join(", ", identityResult.Errors.Select(e => e.Description)), ErrorType.Validation);
            }

            var roleResult = await userManager.AddToRoleAsync(user, UserRole.Patient.ToString());

            if (!roleResult.Succeeded)
            {
                return Result<AuthDto>.Failure( string.Join(", ", roleResult.Errors.Select(e => e.Description)),ErrorType.Validation);
            }

            var patient = new Patient
            {
                ApplicationUserId = user.Id
            };

            await unitOfWork.GetRepository<Patient, int>().AddAsync(patient);
            await unitOfWork.SaveChangesAsync();

            var authDto = await CreateTokenAsync(user);

            return Result<AuthDto>.Success(authDto);
        }

        public async Task<Result<AuthDto>> LoginAsync(LoginDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user is null)  return Result<AuthDto>.Failure( "Invalid email or password.", ErrorType.Unauthorized);
            

            var isPasswordValid = await userManager.CheckPasswordAsync(user, dto.Password);

            if (!isPasswordValid)return Result<AuthDto>.Failure( "Invalid email or password.", ErrorType.Unauthorized);
            

            var authDto = await CreateTokenAsync(user);

            return Result<AuthDto>.Success(authDto);
        }

        private async Task<AuthDto> CreateTokenAsync(ApplicationUser user)
        {
            var roles = await userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiresAt = DateTime.Now.AddMinutes(int.Parse(configuration["JWT:DurationInMinutes"]!));

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:Issuer"],
                audience: configuration["JWT:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new AuthDto
            {
                FullName = user.FullName,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? string.Empty,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt
            };
        }
    }
}
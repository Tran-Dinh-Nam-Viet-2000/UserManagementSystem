using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using UMS.Auth.Application.Request;
using UMS.Auth.Application.Response;
using UMS.Auth.Application.Services.Interfaces;
using UMS.Auth.Domain.Dtos;
using UMS.Auth.Domain.Entities;
using UMS.Auth.Domain.Interfaces;
using UMS.Shared.Application.Interface;
using UMS.Shared.Common.Constants;
using UMS.Shared.Common.Responses;
using UMS.Users.Domain.Entities;
using UMS.Users.Domain.Interface;

namespace UMS.Auth.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEmailConfirmationRepository _emailConfirmationRepo;
        private readonly IBaseRepository<User> _userBaseRepo;
        private readonly IBaseRepository<RefreshToken> _refreshTokenRepo;
        private readonly IUnitOfWork _uow;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepo, IEmailConfirmationRepository emailConfirmationRepo, IBaseRepository<User> userBaseRepo,
            IBaseRepository<RefreshToken> refreshTokenRepo, IUnitOfWork uow, IPasswordHasher passwordHasher, IConfiguration configuration)
        {
            _userRepo = userRepo;
            _emailConfirmationRepo = emailConfirmationRepo;
            _userBaseRepo = userBaseRepo;
            _refreshTokenRepo = refreshTokenRepo;
            _uow = uow;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        /// <summary>
        /// Register a account emaill
        /// </summary>
        /// <param name="registerRequest"></param>
        /// <returns></returns>
        public async Task<BaseResponse> AddUserAsync(RegisterRequest registerRequest)
        {
            // Check user exists
            var checkEmail = await _userRepo.IsExistsEmail(registerRequest.Email);
            if(checkEmail) return BaseResponse.Fail(Messages.Auth.EmailExist);

            // Add a user
            var passwordHashed = _passwordHasher.HashPassword(registerRequest.Password);
            var user = new User
            {
                Email = registerRequest.Email,
                PasswordHash = passwordHashed,
                IsDelete = false,
                CreateAt = DateTime.Now,
                UpdateAt = DateTime.Now
            };
            await _userRepo.AddUserAsync(user);
            await _uow.SaveChangesAsync();

            // Add data to verification
            var token = Guid.NewGuid().ToString("N");
            var emailConfirm = new EmailConfirmation
            {
                Token = token,
                UserId = user.Id,
                ExpireAt = DateTime.Now.AddHours(1),
                CreateAt = DateTime.Now,
                UpdateAt = DateTime.Now,
                IsDelete = false
            };
            await _emailConfirmationRepo.CreateTokenAsync(emailConfirm);
            await _uow.SaveChangesAsync();

            return BaseResponse.Ok(Messages.Common.AddSuccess(registerRequest.Email));
        }

        /// <summary>
        /// Verification email after the user registered a account
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<BaseResponse> VerificationEmail(string token)
        {
            var emailConfirm = await _emailConfirmationRepo.GetByTokenAsync(token);
            if (emailConfirm == null) return BaseResponse.Fail(Messages.Common.NotFoundData);

            var user = await _userBaseRepo.GetById(emailConfirm.UserId);
            if (user == null) return BaseResponse.Fail(Messages.Common.NotFoundData);

            user.IsEmailConfirmed = true;
            await _userBaseRepo.UpdateAsync(user);
            await _emailConfirmationRepo.MarkAsTokenAsync(emailConfirm.Id);

            return BaseResponse.Ok(Messages.Common.VerificationEmailSuccess);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _userRepo.GetByNameAsync(loginRequest.Email);
            if (user == null)
            {
                return LoginResponse.Fail(Messages.Auth.EmailNotExist);
            } else if (!user.IsEmailConfirmed)
            {
                return LoginResponse.Fail(Messages.Auth.EmailNotVerify);
            }

            var passwordVerify = _passwordHasher.VerifyHashedPassword(user.PasswordHash, loginRequest.Password);
            if (!passwordVerify) return LoginResponse.Fail(Messages.Auth.PasswordFail);

            var userDto = new UserDto()
            {
                Email = loginRequest.Email,
            };
            var generateJwtoken = GenerateJWToken(userDto);
            var generateRefreshToken = GenerateRefreshToken();

            var refreshToken = new RefreshToken()
            {
                RefreshTokens = generateRefreshToken,
                ExpireDate = DateTime.Now.AddMinutes(3),
                UserId = user.Id,
            };

            await _refreshTokenRepo.AddAsync(refreshToken);

            return LoginResponse.Ok(Messages.Auth.LoginSuccess, generateJwtoken, generateRefreshToken);
        }

        /// <summary>
        /// Method used to generate jwt
        /// </summary>
        /// <returns></returns>
        private string GenerateJWToken(UserDto userDto)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Email, userDto.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"],
                _configuration["Jwt:Issuer"],
                claims,
                expires: DateTime.Now.AddMinutes(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Generate refresh token
        /// </summary>
        /// <returns></returns>
        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}

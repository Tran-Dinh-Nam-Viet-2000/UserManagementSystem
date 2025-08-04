using UMS.Auth.Application.Services;
using UMS.Auth.Application.Services.Interfaces;
using UMS.Auth.Domain.Interfaces;
using UMS.Auth.Infrastructure;
using UMS.Auth.Infrastructure.Security;
using UMS.Infrastructure.Database.Repository;
using UMS.Shared.Application.Interface;
using UMS.Users.Application.Services;
using UMS.Users.Application.Services.Interface;
using UMS.Users.Domain.Interface;
using UMS.Users.Infrastructure.Repository;

namespace UMS.WebApi.Configurations
{
    /// <summary>
    /// Config for dependency injection
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddServicesCollection(this IServiceCollection services)
        {
            // Register Repositories
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEmailConfirmationRepository, EmailConfirmationRepository>();

            // Register Services
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}

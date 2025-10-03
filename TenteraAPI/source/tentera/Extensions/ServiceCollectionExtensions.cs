using tentera.core.Helper;
using tentera.core.Lib;
using tentera.repository.Repository;

namespace tentera.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositoryServices(this IServiceCollection services)
        {
            // Register all repositories here
            services.AddScoped<IAccountLib, AccountLib>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IEmailValidateRepository, EmailValidateRepository>();
            services.AddScoped<IMobileValidateRepository, MobileValidateRepository>();
            services.AddScoped<IOtpHelper, OtpHelper>();
            return services;
        }
    }
}
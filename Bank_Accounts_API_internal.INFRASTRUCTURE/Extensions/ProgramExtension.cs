using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Connection;
using Bank_Accounts_API_internal.CORE.Interface.Models;
using Bank_Accounts_API_internal.CORE.Interface.Models.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Security;
using Bank_Accounts_API_internal.CORE.Service;
using Bank_Accounts_API_internal.CORE.Service.Security;
using Bank_Accounts_API_internal.INFRASTRUCTURE.Repositories;
using Bank_Accounts_API_internal.INFRASTRUCTURE.Repositories.Security;
using Bank_Accounts_API_internal.INFRASTRUCTURE.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Extensions
{
    public static class ProgramExtension
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers(options =>
            {
            });

            services.AddMvcCore().ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = (errorContext) =>
                {
                    var errors = errorContext.ModelState.Values.SelectMany(e => e.Errors.Select(m => new { m.ErrorMessage })).ToList();

                    var result = new
                    {
                        ResponseCode = "1",
                        DescriptionResponseCode = "Error en validación de campos, " + string.Join("|", errors.Select(e => e.ErrorMessage).ToList())
                    };

                    return new Microsoft.AspNetCore.Mvc.OkObjectResult(result);
                };
            });
            services.AddAuthorization();
            services.Configure<ConfigurationLog>(configuration.GetSection(CORE.Interface.Models.Configuration.ConfigurationSection.LogService));
            //services.Configure<ConfigurationMessages>(configuration.GetSection(CORE.Model.Configuration.ConfigurationSection.ConfigurationMessages));
            services.Configure<Connection>(configuration.GetSection("DbModel"));
            services.Configure<Connection>(configuration.GetSection("ConnectionStrings"));
            services.ConfigureWritable<Connection>(configuration.GetSection(CORE.Interface.Models.Configuration.ConfigurationSection.ConnectionStrings));
            services.ConfigureWritable<ConfigurationWeb>(configuration.GetSection(CORE.Interface.Models.Configuration.ConfigurationSection.WebConfiguration));

            /*Configurations*/
            services.AddTransient<IConfigurationService, ConfigurationService>();
            services.AddTransient<ILogService, LogService>();
            services.AddTransient<IDBService, DBService>();
            services.AddTransient<IParseService, ParseService>();
            services.AddTransient<IHttpService, HttpService>();
            services.AddTransient<IBankAccountRepository, BankAccountRepository>();
            services.AddTransient<IBankAccountService, BankAccountService>();
            services.AddTransient<IBankAccountCallSPRepository, BankAccountCallSPRepository>();
            services.AddTransient<IAuthRepository, AuthRepository>();
            services.AddSingleton<ITokenService, TokenService>();
            services.AddScoped<IAuthService, AuthService>();


            // JWT
            var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = configuration["Jwt:Audience"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
                });

        }

        public static void ConfigureWritable<T>(
            this IServiceCollection services,
            IConfigurationSection section,
            string file = "appsettings.json") where T : class, new()
        {
            services.Configure<T>(section);
            services.AddTransient<IWritableOptionsService<T>>(provider =>
            {
                var configuration = (IConfigurationRoot)provider.GetService<IConfiguration>();
                var environment = provider.GetService<IHostEnvironment>();
                var options = provider.GetService<IOptionsMonitor<T>>();
                return new WritableOptionsService<T>(environment, options, configuration, section.Key, file);
            });
        }


        public static void AddUses(this WebApplication app)
        {
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}

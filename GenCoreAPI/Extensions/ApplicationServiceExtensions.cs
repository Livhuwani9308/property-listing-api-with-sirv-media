using GenCoreAPI.Domain;
using GenCoreAPI.Services;
using GenCoreAPI.Services.Interfaces;
using GenCoreAPI.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace GenCoreAPI.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"), c => c.MigrationsAssembly("GenCoreAPI"));
            });

            services.AddMvc();
            services.AddControllers();
            services.AddSwaggerGen(option =>
            {
                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter the Bearer token like this: `Bearer {your JWT token}`",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                option.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            services.AddHttpContextAccessor();
            services.AddSession();
            services.AddDistributedMemoryCache();
            services.AddCors(options =>
            {
                options.AddPolicy("AllowCorsPolicy", c =>
                {
                    c.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                });
            });

            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IResponseHelper, ResponseHelper>();

            services.AddScoped<IMediaService, MediaService>();

            services.AddScoped<SirvAuthService>();

            return services;
        }
    }
}

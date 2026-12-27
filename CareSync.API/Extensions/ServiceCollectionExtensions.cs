using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CareSync.Domain.Contracts;
using CareSync.Infrastructure.Data.DbContext;
using CareSync.Infrastructure.Repositories;
using CareSync.Domain.Entities.user;
using CareSync.Application.IServices;
using CareSync.Infrastructure.Services;
using CareSync.Application.MappingProfile;
using CareSync.Application.Services;

namespace CareSync.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            var allowedOrigins = configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy("AngularPolicy", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            #region Database

            services.AddDbContext<CareSyncDbContext>(options =>
            {
                options.UseSqlServer( configuration.GetConnectionString("DefaultConnection"));
            });

            #endregion

            #region Identity

            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;

                options.User.RequireUniqueEmail = true;


            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<CareSyncDbContext>();
            #endregion

            #region Repository and UnitOfWork

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ISpecialtyService, SpecialtyService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IDoctorScheduleService, DoctorScheduleService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IDoctorReviewService, DoctorReviewService>();
            services.AddScoped<IImageService>(provider =>
            {
                var environment = provider.GetRequiredService<IWebHostEnvironment>();
                var webRootPath = string.IsNullOrWhiteSpace(environment.WebRootPath)
                    ? Path.Combine(environment.ContentRootPath, "wwwroot")
                    : environment.WebRootPath;

                return new ImageService(provider.GetRequiredService<IUnitOfWork>(), webRootPath,
                    provider.GetRequiredService<ILogger<ImageService>>());
            });
            services.AddAutoMapper(typeof(MappingProfile).Assembly);

            #endregion

            return services;
        }
    }
}

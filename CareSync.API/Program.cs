
using System.Globalization;
using System.Threading.Tasks;
using CareSync.API.Extensions;
using CareSync.API.Middleware;
using CareSync.Domain.Entities.user;
using CareSync.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace CareSync.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = args,
                WebRootPath = "wwwroot"
            });

            var webRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
            builder.Environment.WebRootPath = Directory.CreateDirectory(webRootPath).FullName;

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddApplicationServices(builder.Configuration);
            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddSwaggerDocumentation();

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                await SeederAsync.SeedRolesAsync(roleManager);

                await SeederAsync.SeedAdminUserAsync(userManager);
            }
            app.UseMiddleware<GlobalExceptionMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AngularPolicy");
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();


            app.Use(async (context, next) =>
            {
                var language = context.Request.GetTypedHeaders().AcceptLanguage
                    .Where(item => (item.Quality ?? 1) > 0)
                    .OrderByDescending(item => item.Quality ?? 1)
                    .Select(item => item.Value.ToString().ToLowerInvariant())
                    .FirstOrDefault(value => value is "ar" or "ar-eg" or "en" or "en-us");

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language is "ar" or "ar-eg" ? "ar" : "en");

                await next(context);
            });

            app.MapControllers();

            app.Run();
        }
    }
}

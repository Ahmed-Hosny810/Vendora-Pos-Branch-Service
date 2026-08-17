using Pos.BranchService.Application;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Infrastructure.Persistence;
using Pos.BranchService.Infrastructure.Shared;
using Pos.BranchService.WebApi.Extensions;
using Pos.BranchService.WebApi.MiddleWares;
using Pos.BranchService.WebApi.Policies;
using Pos.BranchService.WebApi.Services;
using Serilog;
namespace Pos.BranchService.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                 .WriteTo.Console()
                 .CreateBootstrapLogger();

            builder.Host.UseSerilog((context, services, configuration) =>
            {
                configuration
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext();
            });

            // API Versioning
            builder.Services.AddApiVersioningExtension();

            //-------------------Services Registration-----------------------

            builder.Services.AddPersistenceServices(builder.Configuration);

            builder.Services.AddSharedInfrastructureServices(builder.Configuration);

            builder.Services.AddApplicationLayer();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


            // Authentication and Authorization

            builder.Services.AddAuthenticationServices(builder.Configuration);

            builder.Services.AddAppPolicies();

            builder.Services.AddControllers();

            // Swagger (via extension)
            builder.Services.AddSwaggerExtension();

            var app = builder.Build();

            app.UseMiddleware<ErrorHandlerMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerExtension();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

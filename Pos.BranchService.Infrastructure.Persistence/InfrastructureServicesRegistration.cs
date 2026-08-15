using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Infrastructure.Persistence.Context;
using Pos.BranchService.Infrastructure.Persistence.Repositories;
using Pos.BranchService.Infrastructure.Persistence.UnitofWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
            sqlOptions=> { 
                sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "branch");
            }));

            services.AddScoped(typeof(IGenericRepositoryAsync<,>), typeof(GenericRepositoryAsync<,>));

            services.AddScoped<IBranchRepositoryAsync, BranchRepositoryAsync>();

            services.AddScoped<IBranchOperatingHourRepositoryAsync, BranchOperatingHourRepositoryAsync>();

            services.AddScoped<IPosTerminalRepositoryAsync, PosTerminalRepositoryAsync>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;

        }
    }
}

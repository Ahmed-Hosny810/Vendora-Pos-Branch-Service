using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pos.BranchService.Application.Interfaces.Clients;
using Pos.BranchService.Infrastructure.Shared.Clients;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Shared
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddSharedInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHttpClient<ITenantBillingClient, TenantBillingClient>(client =>
            {
                client.BaseAddress = new Uri(
                    configuration["Services:TenantBilling:BaseUrl"]!);
            });
            return services;
        }
    }
}

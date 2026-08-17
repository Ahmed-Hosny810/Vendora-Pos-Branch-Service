using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Pos.BranchService.Application.Features.Branches.Commands.CreateCommand;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Clients;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Infrastructure.Persistence.Context;
using Pos.BranchService.Infrastructure.Persistence.Repositories;
using Pos.BranchService.Infrastructure.Persistence.UnitofWork;
using Pos.BranchService.IntegrationTests.Fakes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.IntegrationTests
{
    public class TestFixture
    {
        public ServiceProvider ServiceProvider { get; }

        public ApplicationDbContext DbContext { get; }

        public IMediator Mediator { get; }

        public FakeCurrentUserService CurrentUserService { get; }

        public FakeTenantBillingClient TenantBillingClient { get; }

        public TestFixture()
        {
            var services = new ServiceCollection();

            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Warning);
            });

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(
                    $"BranchServiceTestDb_{Guid.NewGuid()}");
            });

            /*
                Register MediatR handlers manually from Application assembly.
                Any handler class from your Application project can be used here.
            */
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(CreateBranchCommandHandler).Assembly);
            });

            /*
                Register repositories.
            */
            services.AddScoped<IBranchRepositoryAsync, BranchRepositoryAsync>();

            services.AddScoped<
                IBranchOperatingHourRepositoryAsync,
                BranchOperatingHourRepositoryAsync>();

            services.AddScoped<
                IPosTerminalRepositoryAsync,
                PosTerminalRepositoryAsync>();

            services.AddScoped(
                typeof(IGenericRepositoryAsync<,>),
                typeof(GenericRepositoryAsync<,>));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            /*
                Fake current user and external services.
            */
            CurrentUserService = new FakeCurrentUserService();
            TenantBillingClient = new FakeTenantBillingClient();

            services.AddSingleton<ICurrentUserService>(CurrentUserService);
            services.AddSingleton<ITenantBillingClient>(TenantBillingClient);

            ServiceProvider = services.BuildServiceProvider();

            DbContext =
                ServiceProvider.GetRequiredService<ApplicationDbContext>();

            Mediator =
                ServiceProvider.GetRequiredService<IMediator>();

            DbContext.Database.EnsureCreated();
        }
    }
}

using OpenIddict.Validation.AspNetCore;
using System.Security.Claims;

namespace Pos.BranchService.WebApi.Policies
{
    public static class AppPolicies
    {
        public const string TenantUserOnly = "TenantUserOnly";
        public const string CanViewBranches = "CanViewBranches";
        public const string CanManageBranches = "CanManageBranches";
        public const string CanManagePosTerminals = "CanManagePosTerminals";
        public const string CanManageBranchOperatingHours = "CanManageBranchOperatingHours";

        public static IServiceCollection AddAppPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy(TenantUserOnly, policy =>
                {
                    policy.AuthenticationSchemes.Add(
                        OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

                    policy.RequireAuthenticatedUser();

                    policy.RequireClaim("user_type", "Tenant");
                    policy.RequireClaim("tenant_id");
                });

                options.AddPolicy(CanViewBranches, policy =>
                {
                    policy.AuthenticationSchemes.Add(
                        OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

                    policy.RequireAuthenticatedUser();

                    policy.RequireAssertion(context =>
                    {
                        var userType = context.User.FindFirst("user_type")?.Value;
                        var tenantId = context.User.FindFirst("tenant_id")?.Value;

                        var roles = context.User.FindAll("role")
                            .Select(x => x.Value)
                            .Concat(context.User.FindAll(ClaimTypes.Role).Select(x => x.Value))
                            .ToList();

                        return userType == "Tenant" &&
                               !string.IsNullOrWhiteSpace(tenantId) &&
                               (
                                   roles.Contains("TenantOwner") ||
                                   roles.Contains("Admin") ||
                                   roles.Contains("Cashier") ||
                                   roles.Contains("InventoryStaff")
                               );
                    });
                });

                options.AddPolicy(CanManageBranches, policy =>
                {
                    policy.AuthenticationSchemes.Add(
                        OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

                    policy.RequireAuthenticatedUser();

                    policy.RequireAssertion(context =>
                    {
                        var userType = context.User.FindFirst("user_type")?.Value;
                        var tenantId = context.User.FindFirst("tenant_id")?.Value;

                        var roles = context.User.FindAll("role")
                            .Select(x => x.Value)
                            .Concat(context.User.FindAll(ClaimTypes.Role).Select(x => x.Value))
                            .ToList();

                        return userType == "Tenant" &&
                               !string.IsNullOrWhiteSpace(tenantId) &&
                               (
                                   roles.Contains("TenantOwner") ||
                                   roles.Contains("Admin")
                               );
                    });
                });

                options.AddPolicy(CanManagePosTerminals, policy =>
                {
                    policy.AuthenticationSchemes.Add(
                        OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

                    policy.RequireAuthenticatedUser();

                    policy.RequireAssertion(context =>
                    {
                        var userType = context.User.FindFirst("user_type")?.Value;
                        var tenantId = context.User.FindFirst("tenant_id")?.Value;

                        var roles = context.User.FindAll("role")
                            .Select(x => x.Value)
                            .Concat(context.User.FindAll(ClaimTypes.Role).Select(x => x.Value))
                            .ToList();

                        return userType == "Tenant" &&
                               !string.IsNullOrWhiteSpace(tenantId) &&
                               (
                                   roles.Contains("TenantOwner") ||
                                   roles.Contains("Admin")
                               );
                    });
                });

                options.AddPolicy(CanManageBranchOperatingHours, policy =>
                {
                    policy.AuthenticationSchemes.Add(
                        OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

                    policy.RequireAuthenticatedUser();

                    policy.RequireAssertion(context =>
                    {
                        var userType = context.User.FindFirst("user_type")?.Value;
                        var tenantId = context.User.FindFirst("tenant_id")?.Value;

                        var roles = context.User.FindAll("role")
                            .Select(x => x.Value)
                            .Concat(context.User.FindAll(ClaimTypes.Role).Select(x => x.Value))
                            .ToList();

                        return userType == "Tenant" &&
                               !string.IsNullOrWhiteSpace(tenantId) &&
                               (
                                   roles.Contains("TenantOwner") ||
                                   roles.Contains("Admin")
                               );
                    });
                });
            });

            return services;
        }
    }
}

using Pos.BranchService.Application.Interfaces.Services;


namespace Pos.BranchService.IntegrationTests.Fakes
{
    public sealed class FakeCurrentUserService : ICurrentUserService
    {
        public Guid TenantIdValue { get; set; } = TestDataFactory.TenantId;

        public string? UserId => TestDataFactory.UserId.ToString();

        public Guid? TenantId => TenantIdValue;

        public string? UserType => "Tenant";

        public IReadOnlyList<string> Roles => ["TenantOwner"];

        public string? AccessToken => "integration-test-access-token";
    }
}

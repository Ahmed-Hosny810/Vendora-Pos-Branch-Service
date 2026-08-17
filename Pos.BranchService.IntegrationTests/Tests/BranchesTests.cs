using FluentAssertions;
using Pos.BranchService.Application.Features.Branches.Commands.CreateCommand;
using Pos.BranchService.Application.Features.Branches.Commands.DeactivateCommand;
using Pos.BranchService.Application.Features.Branches.Commands.SetMainBranch;
using Pos.BranchService.Application.Features.Branches.Commands.UpdateCommand;
using Pos.BranchService.Domain.Constants;
using Microsoft.EntityFrameworkCore;

namespace Pos.BranchService.IntegrationTests.Tests
{
    public class BranchTests
    {
        private readonly TestFixture _fixture;

        public BranchTests()
        {
            _fixture = new TestFixture();
        }

        [Fact]
        public async Task CreateBranch_WhenRequestIsValid_ShouldCreateActiveBranch()
        {
            // Arrange
            var command = new CreateBranchCommand
            {
                NameAr = "فرع مدينة نصر",
                NameEn = "Nasr City Branch",
                Code = "nasr-city",
                Address = "Abbas El Akkad Street",
                City = "Cairo",
                Phone = "+201111111111",
                ReceiptHeader = "Vendora POS",
                AllowNegativeStock = false
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeEmpty();

            var branch = await _fixture.DbContext.Branches
                .FirstOrDefaultAsync(x => x.Id == result.Value);

            branch.Should().NotBeNull();
            branch!.TenantId.Should().Be(TestDataFactory.TenantId);
            branch.Code.Should().Be("NASR-CITY");
            branch.NameEn.Should().Be("Nasr City Branch");
            branch.Status.Should().Be(BranchStatuses.Active);
            branch.IsMain.Should().BeFalse();

            _fixture.TenantBillingClient.IncreaseCallCount.Should().Be(1);
        }

        [Fact]
        public async Task CreateBranch_WhenCodeAlreadyExists_ShouldFail()
        {
            // Arrange
            var existingBranch = TestDataFactory.CreateBranch(
                code: "NASR-CITY");

            await _fixture.DbContext.Branches.AddAsync(existingBranch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new CreateBranchCommand
            {
                NameEn = "Another Branch",
                Code = "nasr-city"
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            result.Errors.Should().Contain(
                "Branch code already exists.");

            var branchesCount =
                await _fixture.DbContext.Branches.CountAsync();

            branchesCount.Should().Be(1);

            _fixture.TenantBillingClient.IncreaseCallCount.Should().Be(0);
        }

        [Fact]
        public async Task CreateBranch_WhenTenantBillingRejectsUsage_ShouldFail()
        {
            // Arrange
            _fixture.TenantBillingClient.ShouldFailIncrease = true;

            var command = new CreateBranchCommand
            {
                NameEn = "New Branch",
                Code = "NEW-BRANCH"
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            result.Errors.Should().Contain(
                "Maximum branch limit reached.");

            var branchesCount =
                await _fixture.DbContext.Branches.CountAsync();

            branchesCount.Should().Be(0);

            _fixture.TenantBillingClient.IncreaseCallCount.Should().Be(1);
        }

        [Fact]
        public async Task UpdateBranch_WhenBranchExists_ShouldUpdateBranch()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(code: "OLD-CODE");

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            _fixture.DbContext.ChangeTracker.Clear();

            var command = new UpdateBranchCommand
            {
                BranchId = branch.Id,
                NameAr = "الفرع المحدث",
                NameEn = "Updated Branch",
                Code = "updated-code",
                Address = "Updated Address",
                City = "Giza",
                Phone = "+202222222222",
                ReceiptHeader = "Updated Header",
                AllowNegativeStock = true
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be(branch.Id);

            _fixture.DbContext.ChangeTracker.Clear();

            var updatedBranch = await _fixture.DbContext.Branches
                .FirstAsync(x => x.Id == branch.Id);

            updatedBranch.Code.Should().Be("UPDATED-CODE");
            updatedBranch.NameEn.Should().Be("Updated Branch");
            updatedBranch.NameAr.Should().Be("الفرع المحدث");
            updatedBranch.City.Should().Be("Giza");
            updatedBranch.AllowNegativeStock.Should().BeTrue();
            updatedBranch.UpdatedAt.Should().NotBeNull();
        }

        [Fact]
        public async Task DeactivateBranch_WhenBranchIsActive_ShouldDeactivateBranch()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                isMain: false,
                status: BranchStatuses.Active);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            _fixture.DbContext.ChangeTracker.Clear();

            var command = new DeactivateBranchCommand
            {
                BranchId = branch.Id
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            _fixture.DbContext.ChangeTracker.Clear();

            var updatedBranch = await _fixture.DbContext.Branches
                .FirstAsync(x => x.Id == branch.Id);

            updatedBranch.Status.Should().Be(BranchStatuses.Inactive);
            updatedBranch.UpdatedAt.Should().NotBeNull();
        }

        [Fact]
        public async Task DeactivateBranch_WhenBranchIsMain_ShouldFail()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                isMain: true,
                status: BranchStatuses.Active);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new DeactivateBranchCommand
            {
                BranchId = branch.Id
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            result.Errors.Should().Contain(
                "Main branch cannot be deactivated. Set another active branch as main first.");

            var updatedBranch = await _fixture.DbContext.Branches
                .FirstAsync(x => x.Id == branch.Id);

            updatedBranch.Status.Should().Be(BranchStatuses.Active);
        }

        [Fact]
        public async Task SetMainBranch_ShouldUnmarkOldMainAndMarkSelectedBranch()
        {
            // Arrange
            var currentMain = TestDataFactory.CreateBranch(
                code: "MAIN",
                isMain: true);

            var selectedBranch = TestDataFactory.CreateBranch(
                code: "SECOND",
                isMain: false);

            await _fixture.DbContext.Branches.AddRangeAsync(
                currentMain,
                selectedBranch);

            await _fixture.DbContext.SaveChangesAsync();

            _fixture.DbContext.ChangeTracker.Clear();

            var command = new SetMainBranchCommand
            {
                BranchId = selectedBranch.Id
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be(selectedBranch.Id);

            _fixture.DbContext.ChangeTracker.Clear();

            var updatedCurrentMain = await _fixture.DbContext.Branches
                .FirstAsync(x => x.Id == currentMain.Id);

            var updatedSelectedBranch = await _fixture.DbContext.Branches
                .FirstAsync(x => x.Id == selectedBranch.Id);

            updatedCurrentMain.IsMain.Should().BeFalse();
            updatedSelectedBranch.IsMain.Should().BeTrue();
        }
    }
}

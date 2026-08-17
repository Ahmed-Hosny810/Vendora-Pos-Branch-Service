using Pos.BranchService.Application.Features.PosTerminals.Commands.ActivateCommand;
using Pos.BranchService.Application.Features.PosTerminals.Commands.CreateCommand;
using Pos.BranchService.Application.Features.PosTerminals.Commands.DeactivateCommand;
using Pos.BranchService.Domain.Constants;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace Pos.BranchService.IntegrationTests.Tests
{
    public class PosTerminalTests
    {
        private readonly TestFixture _fixture;

        public PosTerminalTests()
        {
            _fixture = new TestFixture();
        }

        [Fact]
        public async Task CreatePosTerminal_WhenBranchIsActive_ShouldCreateActiveTerminal()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                status: BranchStatuses.Active);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new CreatePosTerminalCommand
            {
                BranchId = branch.Id,
                Name = "Cashier Terminal",
                DeviceCode = "pos-001"
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeEmpty();

            var terminal = await _fixture.DbContext.PosTerminals
                .FirstOrDefaultAsync(x => x.Id == result.Value);

            terminal.Should().NotBeNull();
            terminal!.TenantId.Should().Be(TestDataFactory.TenantId);
            terminal.BranchId.Should().Be(branch.Id);
            terminal.Name.Should().Be("Cashier Terminal");
            terminal.DeviceCode.Should().Be("POS-001");
            terminal.Status.Should().Be(PosTerminalStatuses.Active);
        }

        [Fact]
        public async Task CreatePosTerminal_WhenBranchIsInactive_ShouldFail()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                status: BranchStatuses.Inactive);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new CreatePosTerminalCommand
            {
                BranchId = branch.Id,
                Name = "Cashier Terminal",
                DeviceCode = "POS-001"
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            result.Errors.Should().Contain(
                "Cannot create terminal for inactive branch.");

            var terminalsCount =
                await _fixture.DbContext.PosTerminals.CountAsync();

            terminalsCount.Should().Be(0);
        }

        [Fact]
        public async Task CreatePosTerminal_WhenDeviceCodeAlreadyExists_ShouldFail()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch();

            var existingTerminal = TestDataFactory.CreatePosTerminal(
                branch.Id,
                deviceCode: "POS-001");

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.PosTerminals.AddAsync(existingTerminal);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new CreatePosTerminalCommand
            {
                BranchId = branch.Id,
                Name = "Another Terminal",
                DeviceCode = "pos-001"
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            result.Errors.Should().Contain(
                "Device code already exists.");

            var terminalsCount =
                await _fixture.DbContext.PosTerminals.CountAsync();

            terminalsCount.Should().Be(1);
        }

        [Fact]
        public async Task DeactivatePosTerminal_WhenTerminalIsActive_ShouldDeactivateTerminal()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch();

            var terminal = TestDataFactory.CreatePosTerminal(
                branch.Id,
                status: PosTerminalStatuses.Active);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.PosTerminals.AddAsync(terminal);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new DeactivatePosTerminalCommand
            {
                BranchId = branch.Id,
                TerminalId = terminal.Id
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var updatedTerminal = await _fixture.DbContext.PosTerminals
                .FirstAsync(x => x.Id == terminal.Id);

            updatedTerminal.Status.Should().Be(
                PosTerminalStatuses.Inactive);
        }

        [Fact]
        public async Task ActivatePosTerminal_WhenTerminalIsInactive_ShouldActivateTerminal()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch();

            var terminal = TestDataFactory.CreatePosTerminal(
                branch.Id,
                status: PosTerminalStatuses.Inactive);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.PosTerminals.AddAsync(terminal);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new ActivatePosTerminalCommand
            {
                BranchId = branch.Id,
                TerminalId = terminal.Id
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var updatedTerminal = await _fixture.DbContext.PosTerminals
                .FirstAsync(x => x.Id == terminal.Id);

            updatedTerminal.Status.Should().Be(
                PosTerminalStatuses.Active);
        }

        [Fact]
        public async Task DeactivatePosTerminal_WhenTerminalBelongsToAnotherTenant_ShouldFail()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                tenantId: TestDataFactory.OtherTenantId);

            var terminal = TestDataFactory.CreatePosTerminal(
                branch.Id,
                tenantId: TestDataFactory.OtherTenantId);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.PosTerminals.AddAsync(terminal);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new DeactivatePosTerminalCommand
            {
                BranchId = branch.Id,
                TerminalId = terminal.Id
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            var updatedTerminal = await _fixture.DbContext.PosTerminals
                .FirstAsync(x => x.Id == terminal.Id);

            updatedTerminal.Status.Should().Be(
                PosTerminalStatuses.Active);
        }
    }
}

using Pos.BranchService.Application.Features.BranchOperatingHours.Commands.SetWeeklySchedule;
using Pos.BranchService.Application.Features.BranchOperatingHours.Commands.UpdateDay;
using Pos.BranchService.Application.Features.BranchOperatingHours.DTOS;
using Pos.BranchService.Domain.Constants;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace Pos.BranchService.IntegrationTests.Tests
{
    public class BranchOperatingHoursTests
    {
        private readonly TestFixture _fixture;

        public BranchOperatingHoursTests()
        {
            _fixture = new TestFixture();
        }

        [Fact]
        public async Task SetBranchOperatingHours_WhenBranchIsActive_ShouldCreateWeeklySchedule()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                status: BranchStatuses.Active);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new SetBranchOperatingHoursCommand
            {
                BranchId = branch.Id,
                OperatingHours = new List<BranchOperatingHourItemDto>
                {
                    new BranchOperatingHourItemDto
                    {
                        DayOfWeek = DayOfWeek.Monday,
                        OpenTime = new TimeOnly(9, 0),
                        CloseTime = new TimeOnly(17, 0),
                        IsClosed = false
                    },
                    new BranchOperatingHourItemDto
                    {
                        DayOfWeek = DayOfWeek.Tuesday,
                        OpenTime = new TimeOnly(10, 0),
                        CloseTime = new TimeOnly(18, 0),
                        IsClosed = false
                    },
                    new BranchOperatingHourItemDto
                    {
                        DayOfWeek = DayOfWeek.Friday,
                        IsClosed = true
                    }
                }
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var operatingHours =
                await _fixture.DbContext.BranchOperatingHours
                    .Where(x => x.BranchId == branch.Id)
                    .OrderBy(x => x.DayOfWeek)
                    .ToListAsync();

            operatingHours.Should().HaveCount(3);

            var monday = operatingHours.Single(
                x => x.DayOfWeek == DayOfWeek.Monday);

            monday.OpenTime.Should().Be(new TimeOnly(9, 0));
            monday.CloseTime.Should().Be(new TimeOnly(17, 0));
            monday.IsClosed.Should().BeFalse();

            var friday = operatingHours.Single(
                x => x.DayOfWeek == DayOfWeek.Friday);

            friday.IsClosed.Should().BeTrue();
            friday.OpenTime.Should().BeNull();
            friday.CloseTime.Should().BeNull();
        }

        [Fact]
        public async Task SetBranchOperatingHours_WhenScheduleExists_ShouldReplaceExistingSchedule()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch();

            var existingOperatingHour =
                TestDataFactory.CreateOperatingHour(
                    branch.Id,
                    DayOfWeek.Monday);

            await _fixture.DbContext.Branches.AddAsync(branch);

            await _fixture.DbContext.BranchOperatingHours.AddAsync(
                existingOperatingHour);

            await _fixture.DbContext.SaveChangesAsync();

            var command = new SetBranchOperatingHoursCommand
            {
                BranchId = branch.Id,
                OperatingHours = new List<BranchOperatingHourItemDto>
                {
                    new BranchOperatingHourItemDto
                    {
                        DayOfWeek = DayOfWeek.Sunday,
                        OpenTime = new TimeOnly(8, 0),
                        CloseTime = new TimeOnly(16, 0),
                        IsClosed = false
                    }
                }
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var operatingHours =
                await _fixture.DbContext.BranchOperatingHours
                    .Where(x => x.BranchId == branch.Id)
                    .ToListAsync();

            operatingHours.Should().ContainSingle();
            operatingHours[0].DayOfWeek.Should().Be(DayOfWeek.Sunday);
            operatingHours[0].OpenTime.Should().Be(new TimeOnly(8, 0));
            operatingHours[0].CloseTime.Should().Be(new TimeOnly(16, 0));
        }

        [Fact]
        public async Task SetBranchOperatingHours_WhenBranchIsInactive_ShouldFail()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch(
                status: BranchStatuses.Inactive);

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new SetBranchOperatingHoursCommand
            {
                BranchId = branch.Id,
                OperatingHours = new List<BranchOperatingHourItemDto>
                {
                    new BranchOperatingHourItemDto
                    {
                        DayOfWeek = DayOfWeek.Monday,
                        OpenTime = new TimeOnly(9, 0),
                        CloseTime = new TimeOnly(17, 0),
                        IsClosed = false
                    }
                }
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsFailure.Should().BeTrue();

            result.Errors.Should().Contain(
                "Cannot update operating hours for inactive branch.");

            var operatingHoursCount =
                await _fixture.DbContext.BranchOperatingHours.CountAsync();

            operatingHoursCount.Should().Be(0);
        }

        [Fact]
        public async Task UpdateBranchOperatingHour_WhenDayExists_ShouldUpdateDay()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch();

            var operatingHour = TestDataFactory.CreateOperatingHour(
                branch.Id,
                DayOfWeek.Monday);

            await _fixture.DbContext.Branches.AddAsync(branch);

            await _fixture.DbContext.BranchOperatingHours.AddAsync(
                operatingHour);

            await _fixture.DbContext.SaveChangesAsync();

            var command = new UpdateBranchOperatingHourCommand
            {
                BranchId = branch.Id,
                DayOfWeek = DayOfWeek.Monday,
                OpenTime = new TimeOnly(10, 0),
                CloseTime = new TimeOnly(20, 0),
                IsClosed = false
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var updatedOperatingHour =
                await _fixture.DbContext.BranchOperatingHours
                    .FirstAsync(x => x.Id == operatingHour.Id);

            updatedOperatingHour.OpenTime.Should().Be(
                new TimeOnly(10, 0));

            updatedOperatingHour.CloseTime.Should().Be(
                new TimeOnly(20, 0));

            updatedOperatingHour.IsClosed.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateBranchOperatingHour_WhenDayDoesNotExist_ShouldCreateDay()
        {
            // Arrange
            var branch = TestDataFactory.CreateBranch();

            await _fixture.DbContext.Branches.AddAsync(branch);
            await _fixture.DbContext.SaveChangesAsync();

            var command = new UpdateBranchOperatingHourCommand
            {
                BranchId = branch.Id,
                DayOfWeek = DayOfWeek.Friday,
                IsClosed = true
            };

            // Act
            var result = await _fixture.Mediator.Send(command);

            // Assert
            result.IsSuccess.Should().BeTrue();

            var operatingHour =
                await _fixture.DbContext.BranchOperatingHours
                    .FirstOrDefaultAsync(
                        x => x.BranchId == branch.Id &&
                             x.DayOfWeek == DayOfWeek.Friday);

            operatingHour.Should().NotBeNull();
            operatingHour!.TenantId.Should().Be(TestDataFactory.TenantId);
            operatingHour.IsClosed.Should().BeTrue();
            operatingHour.OpenTime.Should().BeNull();
            operatingHour.CloseTime.Should().BeNull();
        }
    }
}

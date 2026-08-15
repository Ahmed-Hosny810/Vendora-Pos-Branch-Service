using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pos.BranchService.Application.Features.BranchOperatingHours.Commands.SetWeeklySchedule;
using Pos.BranchService.Application.Features.BranchOperatingHours.Commands.UpdateDay;
using Pos.BranchService.Application.Features.BranchOperatingHours.DTOS;
using Pos.BranchService.Application.Features.BranchOperatingHours.Queries.GetByBranch;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.WebApi.Policies;

namespace Pos.BranchService.WebApi.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize(Policy = AppPolicies.CanManageBranchOperatingHours)]
    public class BranchOperatingHoursController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchOperatingHoursController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<Response<IReadOnlyList<BranchOperatingHourDto>>>> GetByBranchId(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetBranchOperatingHoursQuery
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<IReadOnlyList<BranchOperatingHourDto>>(
                    string.Join(", ", result.Errors)));
            }

            return Ok(new Response<IReadOnlyList<BranchOperatingHourDto>>(
                result.Value!,
                "Branch operating hours retrieved successfully."));
        }

        [HttpPut]
        public async Task<ActionResult<Response<string>>> SetWeeklySchedule(
            Guid branchId,
            [FromBody] SetBranchOperatingHoursCommand command,
            CancellationToken cancellationToken)
        {
            command.BranchId = branchId;

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<string>(
                    string.Join(", ", result.Errors)));
            }

            return Ok(new Response<string>(
                "Updated",
                "Branch operating hours updated successfully."));
        }

        [HttpPut("{dayOfWeek}")]
        public async Task<ActionResult<Response<string>>> UpdateDay(
            Guid branchId,
            DayOfWeek dayOfWeek,
            [FromBody] UpdateBranchOperatingHourCommand command,
            CancellationToken cancellationToken)
        {
            command.BranchId = branchId;
            command.DayOfWeek = dayOfWeek;

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<string>(
                    string.Join(", ", result.Errors)));
            }

            return Ok(new Response<string>(
                "Updated",
                "Branch operating hour updated successfully."));
        }
    }
}


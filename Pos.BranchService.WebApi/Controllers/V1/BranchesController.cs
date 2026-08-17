using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pos.BranchService.Application.Features.Branches.Commands.ActivateCommand;
using Pos.BranchService.Application.Features.Branches.Commands.CreateCommand;
using Pos.BranchService.Application.Features.Branches.Commands.DeactivateCommand;
using Pos.BranchService.Application.Features.Branches.Commands.SetMainBranch;
using Pos.BranchService.Application.Features.Branches.Commands.UpdateCommand;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Features.Branches.Queries.GetAllQuery;
using Pos.BranchService.Application.Features.Branches.Queries.GetByIdQuery;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.WebApi.Policies;

namespace Pos.BranchService.WebApi.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize(Policy = AppPolicies.CanManageBranches)]
    public class BranchesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Response<Guid>>> Create(
            [FromBody] CreateBranchCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<Guid>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<Guid>(
                data: result.Value!,
                message: "Branch created successfully."));
        }

        [HttpGet]
        public async Task<ActionResult<Response<IReadOnlyList<BranchDto>>>> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetAllBranchesQuery(),
                cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<IReadOnlyList<BranchDto>>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<IReadOnlyList<BranchDto>>(
                data: result.Value!,
                message: "Branches retrieved successfully."));
        }

        [HttpGet("{branchId:guid}")]
        public async Task<ActionResult<Response<BranchDto>>> GetById(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetBranchByIdQuery
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
            {
                return NotFound(new Response<BranchDto>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<BranchDto>(
                data: result.Value!,
                message: "Branch retrieved successfully."));
        }

        [HttpPut("{branchId:guid}")]
        public async Task<ActionResult<Response<Guid>>> Update(
             Guid branchId,
             [FromBody] UpdateBranchCommand command,
             CancellationToken cancellationToken)
        {
            command.BranchId = branchId; 

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<Guid>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<Guid>(
                data: result.Value!,
                message: "Branch updated successfully."));
        }

        [HttpPost("{branchId:guid}/activate")]
        public async Task<ActionResult<Response<string>>> Activate(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ActivateBranchCommand
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<string>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<string>(
                data: "Activated",
                message: "Branch activated successfully."));
        }

        [HttpPost("{branchId:guid}/deactivate")]
        public async Task<ActionResult<Response<string>>> Deactivate(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new DeactivateBranchCommand
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<string>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<string>(
                data: "Deactivated",
                message: "Branch deactivated successfully."));
        }

        [HttpPost("set-main")]
        public async Task<ActionResult<Response<Guid>>> SetMain(
           [FromQuery] Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SetMainBranchCommand
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
            {
                return BadRequest(new Response<Guid>(
                    message: string.Join(", ", result.Errors)));
            }

            return Ok(new Response<Guid>(
                data: result.Value!,
                message: "Main branch updated successfully."));
        }
    }
}
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
        public async Task<ActionResult<Response<Guid>>> Create([FromBody] CreateBranchCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(new Response<Guid>(
                 result.Value,
                 "Branch created successfully."));
        }

        [HttpGet]
        public async Task<ActionResult<Response<IReadOnlyList<BranchDto>>>> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetAllBranchesQuery(),
                cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(new Response<IReadOnlyList<BranchDto>>(
                result.Value,
                "Branches retrieved successfully."));
        }

        [HttpGet("{branchId:guid}")]
        public async Task<ActionResult<Response<BranchDto>>> GetById(Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetBranchByIdQuery
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(new Response<BranchDto>(
                result.Value,
                "Branch retrieved successfully."));
        }

        [HttpPut]
        public async Task<ActionResult<Response<Guid>>> Update([FromBody] UpdateBranchCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(new Response<Guid>(
                result.Value,
                "Branch updated successfully."));
        }

        [HttpPost("activate")]
        public async Task<ActionResult<Response<string>>> Activate(Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ActivateBranchCommand
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(new Response<string>(
                "Activated",
                "Branch activated successfully."));
        }

        [HttpPost("deactivate")]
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

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(new Response<string>(
                "Deactivated",
                "Branch deactivated successfully."));
        }

        [HttpPost("set-main")]
        public async Task<ActionResult<Response<Guid>>> SetMain(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new SetMainBranchCommand
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(new Response<Guid>(
                result.Value,
                "Main branch updated successfully."));
        }
    }
}

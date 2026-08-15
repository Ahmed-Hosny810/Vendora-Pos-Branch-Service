using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pos.BranchService.Application.Features.PosTerminals.Commands.ActivateCommand;
using Pos.BranchService.Application.Features.PosTerminals.Commands.CreateCommand;
using Pos.BranchService.Application.Features.PosTerminals.Commands.DeactivateCommand;
using Pos.BranchService.Application.Features.PosTerminals.Commands.UpdateCommand;
using Pos.BranchService.Application.Features.PosTerminals.DTOS;
using Pos.BranchService.Application.Features.PosTerminals.Queries.GetActiveByBranch;
using Pos.BranchService.Application.Features.PosTerminals.Queries.GetByBranchId;
using Pos.BranchService.Application.Features.PosTerminals.Queries.GetById;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.WebApi.Policies;

namespace Pos.BranchService.WebApi.Controllers.V1
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize(Policy = AppPolicies.CanManagePosTerminals)]
    public class PosTerminalsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PosTerminalsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Response<Guid>>> Create(
            Guid branchId,
            [FromBody] CreatePosTerminalCommand command,
            CancellationToken cancellationToken)
        {
            command.BranchId = branchId;

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
                return BadRequest(new Response<Guid>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<Guid>(
                result.Value!,
                "POS terminal created successfully."));
        }

        [HttpGet]
        public async Task<ActionResult<Response<IReadOnlyList<PosTerminalDto>>>> GetByBranchId(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetPosTerminalsByBranchIdQuery
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(new Response<IReadOnlyList<PosTerminalDto>>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<IReadOnlyList<PosTerminalDto>>(
                result.Value!,
                "POS terminals retrieved successfully."));
        }

        [HttpGet("active")]
        public async Task<ActionResult<Response<IReadOnlyList<PosTerminalDto>>>> GetActiveByBranchId(
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetActivePosTerminalsByBranchIdQuery
                {
                    BranchId = branchId
                },
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(new Response<IReadOnlyList<PosTerminalDto>>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<IReadOnlyList<PosTerminalDto>>(
                result.Value!,
                "Active POS terminals retrieved successfully."));
        }

        [HttpGet("{terminalId:guid}")]
        public async Task<ActionResult<Response<PosTerminalDto>>> GetById(
            Guid branchId,
            Guid terminalId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetPosTerminalByIdQuery
                {
                    BranchId = branchId,
                    TerminalId = terminalId
                },
                cancellationToken);

            if (result.IsFailure)
                return NotFound(new Response<PosTerminalDto>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<PosTerminalDto>(
                result.Value!,
                "POS terminal retrieved successfully."));
        }

        [HttpPut]
        public async Task<ActionResult<Response<Guid>>> Update(
            Guid branchId,
            Guid terminalId,
            [FromBody] UpdatePosTerminalCommand command,
            CancellationToken cancellationToken)
        {
            command.BranchId = branchId;
            command.TerminalId = terminalId;

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsFailure)
                return BadRequest(new Response<Guid>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<Guid>(
                result.Value,
                "POS terminal updated successfully."));
        }

        [HttpPost("activate")]
        public async Task<ActionResult<Response<string>>> Activate(
            Guid branchId,
            Guid terminalId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ActivatePosTerminalCommand
                {
                    BranchId = branchId,
                    TerminalId = terminalId
                },
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(new Response<string>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<string>(
                "Activated",
                "POS terminal activated successfully."));
        }

        [HttpPost("deactivate")]
        public async Task<ActionResult<Response<string>>> Deactivate(
            Guid branchId,
            Guid terminalId,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new DeactivatePosTerminalCommand
                {
                    BranchId = branchId,
                    TerminalId = terminalId
                },
                cancellationToken);

            if (result.IsFailure)
                return BadRequest(new Response<string>(
                    string.Join(", ", result.Errors)));

            return Ok(new Response<string>(
                "Deactivated",
                "POS terminal deactivated successfully."));
        }

    }
}

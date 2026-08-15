using MediatR;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.Commands.DeactivateCommand
{
    public class DeactivatePosTerminalCommand : IRequest<Result>
    {
        public Guid BranchId { get; set; }

        public Guid TerminalId { get; set; }
    }

    public class DeactivatePosTerminalCommandHandler
        : IRequestHandler<DeactivatePosTerminalCommand, Result>
    {
        private readonly IPosTerminalRepositoryAsync _posTerminalRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;

        public DeactivatePosTerminalCommandHandler(
            IPosTerminalRepositoryAsync posTerminalRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork)
        {
            _posTerminalRepository = posTerminalRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            DeactivatePosTerminalCommand request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result.Failure("TenantId claim is missing.");

            var terminal = await _posTerminalRepository.GetByIdBranchIdAndTenantIdAsync(
                tenantId.Value,
                request.BranchId,
                request.TerminalId,
                cancellationToken);

            if (terminal == null)
                return Result.Failure($"Terminal with Id {request.TerminalId} not found.");

            if (terminal.Status == PosTerminalStatuses.Inactive)
                return Result.Failure("Terminal is already inactive.");

            terminal.Status = PosTerminalStatuses.Inactive;

            _posTerminalRepository.Update(terminal);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

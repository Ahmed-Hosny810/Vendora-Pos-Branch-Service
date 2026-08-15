using MediatR;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.Commands.UpdateCommand
{
    public class UpdatePosTerminalCommand : IRequest<Result<Guid>>
    {
        public Guid BranchId { get; set; }

        public Guid TerminalId { get; set; }

        public string Name { get; set; } = null!;

        public string DeviceCode { get; set; } = null!;
    }

    public class UpdatePosTerminalCommandHandler
        : IRequestHandler<UpdatePosTerminalCommand, Result<Guid>>
    {
        private readonly IPosTerminalRepositoryAsync _posTerminalRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePosTerminalCommandHandler(
            IPosTerminalRepositoryAsync posTerminalRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork)
        {
            _posTerminalRepository = posTerminalRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            UpdatePosTerminalCommand request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<Guid>.Failure("TenantId claim is missing.");

            var terminal = await _posTerminalRepository.GetByIdBranchIdAndTenantIdAsync(
                tenantId.Value,
                request.BranchId,
                request.TerminalId,
                cancellationToken);

            if (terminal == null)
                return Result<Guid>.Failure($"Terminal with Id {request.TerminalId} not found.");

            var normalizedDeviceCode = request.DeviceCode.Trim().ToUpperInvariant();

            var existingTerminal = await _posTerminalRepository.GetByDeviceCodeAsync(
                tenantId.Value,
                normalizedDeviceCode,
                cancellationToken);

            if (existingTerminal != null && existingTerminal.Id != terminal.Id)
                return Result<Guid>.Failure("Device code already exists.");

            terminal.Name = request.Name.Trim();
            terminal.DeviceCode = normalizedDeviceCode;

            _posTerminalRepository.Update(terminal);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(terminal.Id);
        }
    }
}

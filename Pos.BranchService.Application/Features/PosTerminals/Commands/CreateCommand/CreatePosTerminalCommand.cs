using MediatR;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.Commands.CreateCommand
{
    public class CreatePosTerminalCommand : IRequest<Result<Guid>>
    {
        public Guid BranchId { get; set; }

        public string Name { get; set; } = null!;

        public string DeviceCode { get; set; } = null!;
    }

    public class CreatePosTerminalCommandHandler
        : IRequestHandler<CreatePosTerminalCommand, Result<Guid>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IPosTerminalRepositoryAsync _posTerminalRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePosTerminalCommandHandler(
            IBranchRepositoryAsync branchRepository,
            IPosTerminalRepositoryAsync posTerminalRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork)
        {
            _branchRepository = branchRepository;
            _posTerminalRepository = posTerminalRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreatePosTerminalCommand request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<Guid>.Failure("TenantId  is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                request.BranchId,
                tenantId.Value,
                cancellationToken);

            if (branch == null)
                return Result<Guid>.Failure($"Branch with Id {request.BranchId} not found.");

            if (branch.Status != BranchStatuses.Active)
                return Result<Guid>.Failure("Cannot create terminal for inactive branch.");

            var normalizedDeviceCode = request.DeviceCode.Trim().ToUpperInvariant();

            var deviceCodeExists = await _posTerminalRepository.IsDeviceCodeExistsAsync(
                tenantId.Value,
                normalizedDeviceCode,
                cancellationToken);

            if (deviceCodeExists)
                return Result<Guid>.Failure("Device code already exists.");

            var terminal = new PosTerminal
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId.Value,
                BranchId = request.BranchId,
                Name = request.Name.Trim(),
                DeviceCode = normalizedDeviceCode,
                Status = PosTerminalStatuses.Active
            };

            await _posTerminalRepository.AddAsync(terminal);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(terminal.Id);
        }
    }
}

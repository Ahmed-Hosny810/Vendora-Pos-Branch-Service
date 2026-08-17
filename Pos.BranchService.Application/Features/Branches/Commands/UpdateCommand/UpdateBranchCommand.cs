using MediatR;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Commands.UpdateCommand
{
    public class UpdateBranchCommand :IRequest<Result<Guid>>
    {
        public Guid BranchId { get; set; }
        public string Code { get; set; } = null!;

        public string? NameAr { get; set; }

        public string NameEn { get; set; } = null!;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Phone { get; set; }

        public string? ReceiptHeader { get; set; }

        public bool AllowNegativeStock { get; set; }
    }
    public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, Result<Guid>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public UpdateBranchCommandHandler(
            IBranchRepositoryAsync branchRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _branchRepository = branchRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }
        public async Task<Result<Guid>> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<Guid>.Failure("TenantId claim is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                request.BranchId,
                tenantId.Value,
                cancellationToken);

            if (branch == null)
                return Result<Guid>.Failure($"Branch with Id {request.BranchId} not found.");

            var normalizedCode = request.Code.Trim().ToUpperInvariant();

            var existingBranchWithSameCode = await _branchRepository.GetBranchByCodeAsync(tenantId.Value,normalizedCode,
                cancellationToken);

            if (existingBranchWithSameCode != null &&
                existingBranchWithSameCode.Id != branch.Id)
            {
                return Result<Guid>.Failure("Branch code already exists.");
            }

            branch.NameAr = string.IsNullOrWhiteSpace(request.NameAr)
                ? null
                : request.NameAr.Trim();

            branch.NameEn = request.NameEn.Trim();
            branch.Code = normalizedCode;
            branch.Address = request.Address?.Trim();
            branch.City = request.City?.Trim();
            branch.Phone = request.Phone?.Trim();
            branch.ReceiptHeader = request.ReceiptHeader?.Trim();
            branch.AllowNegativeStock = request.AllowNegativeStock;
            branch.UpdatedAt = DateTime.UtcNow;

            _branchRepository.Update(branch);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(branch.Id);
        }
    }
}

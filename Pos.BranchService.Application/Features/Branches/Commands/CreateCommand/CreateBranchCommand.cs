using MediatR;
using Microsoft.Extensions.Logging;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Clients;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;


namespace Pos.BranchService.Application.Features.Branches.Commands.CreateCommand
{
    public class CreateBranchCommand:IRequest<Result<Guid>>
    {
        public string? NameAr { get; set; }

        public string NameEn { get; set; } = null!;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Phone { get; set; }
        public string Code { get; set; } = null!;

        public bool IsMain { get; set; }

        public string? ReceiptHeader { get; set; }

        public bool AllowNegativeStock { get; set; }
    }
    public class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, Result<Guid>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly ICurrentUserService _userService;
        private readonly ITenantBillingClient _tenantBillingClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateBranchCommandHandler> _logger;

        public CreateBranchCommandHandler(IBranchRepositoryAsync branchRepository,
            ICurrentUserService userService,ITenantBillingClient tenantBillingClient
            ,IUnitOfWork unitOfWork,ILogger<CreateBranchCommandHandler> logger)
        {
            _branchRepository = branchRepository;
            _userService = userService;
            _tenantBillingClient = tenantBillingClient;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<Result<Guid>> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId=_userService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
            {
                return Result<Guid>.Failure("Failed to Create new branch, TenantId claim is missing.");
            }
            var normalizedCode = request.Code.Trim().ToUpperInvariant();

            var codeExists = await _branchRepository.IsBranchCodeExistsAsync(tenantId.Value,normalizedCode,cancellationToken);

            if (codeExists)
            {
                return Result<Guid>.Failure("Branch code already exists.");
            }

            var usageIncreased = false;
            try
            {
                var usageResult = await _tenantBillingClient.IncreaseBranchUsageAsync(
                     new IncreaseBranchUsageRequest
                     {
                         TenantId = tenantId.Value
                     },
                     cancellationToken);

                if (usageResult.IsFailure)
                    return Result<Guid>.Failure(usageResult.Errors.ToArray());

                usageIncreased = true;

                var branch = new Branch
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId.Value,
                    Code = normalizedCode,
                    NameAr = string.IsNullOrWhiteSpace(request.NameAr)? null: request.NameAr.Trim(),
                    NameEn = request.NameEn.Trim(),
                    Address = request.Address?.Trim(),
                    City = request.City?.Trim(),
                    Phone = request.Phone?.Trim(),
                    IsMain = false,
                    Status = BranchStatuses.Active,
                    ReceiptHeader = request.ReceiptHeader?.Trim(),
                    AllowNegativeStock = request.AllowNegativeStock,
                    CreatedAt = DateTime.UtcNow
                };

                await _branchRepository.AddAsync(branch);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Branch created successfully with Id {BranchId} for TenantId {TenantId}",
                    branch.Id, tenantId);

                return Result<Guid>.Success(branch.Id);
            }
            catch
            {
                if (usageIncreased)
                {
                    try
                    {
                        var rollbackResult = await _tenantBillingClient.DecreaseBranchUsageAsync(
                             new DecreaseBranchUsageRequest
                             {
                                 TenantId = tenantId.Value
                             },
                             cancellationToken);
                    }
                    catch (Exception rollbackException)
                    {
                        _logger.LogError(
                            rollbackException,
                            "Failed to rollback Branch usage for TenantId {TenantId}",
                            tenantId);
                    }
                }

                throw;
            }
        }
    }
}

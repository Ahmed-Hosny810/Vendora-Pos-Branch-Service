using MediatR;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;


namespace Pos.BranchService.Application.Features.Branches.Commands.SetMainBranch
{
    public class SetMainBranchCommand : IRequest<Result<Guid>>
    {
        public Guid BranchId { get; set; }
    }

    public class SetMainBranchCommandHandler
        : IRequestHandler<SetMainBranchCommand, Result<Guid>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public SetMainBranchCommandHandler(
            IBranchRepositoryAsync branchRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _branchRepository = branchRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<Guid>> Handle(SetMainBranchCommand request,CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<Guid>.Failure("TenantId claim is missing.");

            var selectedBranch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                tenantId.Value,
                request.BranchId,
                cancellationToken);

            if (selectedBranch == null)
                return Result<Guid>.Failure($"Branch with Id {request.BranchId} not found.");

            if (selectedBranch.Status != BranchStatuses.Active)
                return Result<Guid>.Failure("Only active branches can be set as main branch.");

            if (selectedBranch.IsMain)
                return Result<Guid>.Success(selectedBranch.Id);

            var currentMainBranch = await _branchRepository.GetMainBranchAsync(
                tenantId.Value,
                cancellationToken);

            if (currentMainBranch != null)
            {
                currentMainBranch.IsMain = false;
                currentMainBranch.UpdatedAt = DateTime.UtcNow;

                _branchRepository.Update(currentMainBranch);
            }

            selectedBranch.IsMain = true;
            selectedBranch.UpdatedAt = DateTime.UtcNow;

            _branchRepository.Update(selectedBranch);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(selectedBranch.Id);
        }
    }
}

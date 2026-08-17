using MediatR;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;


namespace Pos.BranchService.Application.Features.Branches.Commands.DeactivateCommand
{
    public class DeactivateBranchCommand:IRequest<Result>
    {
        public Guid BranchId { get; set; }
    }
    public class DeactivateBranchCommandHandler : IRequestHandler<DeactivateBranchCommand, Result>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public DeactivateBranchCommandHandler(
            IBranchRepositoryAsync branchRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _branchRepository = branchRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }
        public async Task<Result> Handle(DeactivateBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result.Failure("TenantId claim is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                request.BranchId,
                tenantId.Value,
                cancellationToken);

            if (branch == null)
                return Result.Failure($"Branch with Id {request.BranchId} not found.");

            if (branch.Status != BranchStatuses.Active)
                return Result.Failure("Branch is not active.");

            if (branch.IsMain)
                return Result.Failure("Main branch cannot be deactivated. Set another active branch as main first.");


            branch.Deactivate();

            _branchRepository.Update(branch);

            await _unitOfWork.SaveChangesAsync();

            return Result.Success();
        }
    }
}

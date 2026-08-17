using AutoMapper;
using MediatR;
using Pos.BranchService.Application.Features.BranchOperatingHours.DTOS;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;


namespace Pos.BranchService.Application.Features.BranchOperatingHours.Queries.GetByBranch
{
    public class GetBranchOperatingHoursQuery: IRequest<Result<IReadOnlyList<BranchOperatingHourDto>>>
    {
        public Guid BranchId { get; set; }
    }

    public class GetBranchOperatingHoursQueryHandler
        : IRequestHandler<GetBranchOperatingHoursQuery, Result<IReadOnlyList<BranchOperatingHourDto>>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IBranchOperatingHourRepositoryAsync _operatingHourRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public GetBranchOperatingHoursQueryHandler(
            IBranchRepositoryAsync branchRepository,
            IBranchOperatingHourRepositoryAsync operatingHourRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _branchRepository = branchRepository;
            _operatingHourRepository = operatingHourRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<BranchOperatingHourDto>>> Handle(
            GetBranchOperatingHoursQuery request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<IReadOnlyList<BranchOperatingHourDto>>.Failure("TenantId claim is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                request.BranchId,
                tenantId.Value,
                cancellationToken);

            if (branch == null)
                return Result<IReadOnlyList<BranchOperatingHourDto>>.Failure(
                    $"Branch with Id {request.BranchId} not found.");

            var operatingHours = await _operatingHourRepository.GetByBranchIdAsync(
                tenantId.Value,
                request.BranchId,
                cancellationToken);

            var result = _mapper.Map<IReadOnlyList<BranchOperatingHourDto>>(operatingHours);

            return Result<IReadOnlyList<BranchOperatingHourDto>>.Success(result);
        }
    }
}

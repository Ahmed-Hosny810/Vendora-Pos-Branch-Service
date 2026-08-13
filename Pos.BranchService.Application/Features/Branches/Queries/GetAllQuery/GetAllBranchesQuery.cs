using AutoMapper;
using MediatR;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Queries.GetAllQuery
{
    public class GetAllBranchesQuery : IRequest<Result<IReadOnlyList<BranchDto>>>
    {
    }
    public class GetAllBranchesQueryHandler
        : IRequestHandler<GetAllBranchesQuery, Result<IReadOnlyList<BranchDto>>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public GetAllBranchesQueryHandler(
            IBranchRepositoryAsync branchRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _branchRepository = branchRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<BranchDto>>> Handle(
            GetAllBranchesQuery request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<IReadOnlyList<BranchDto>>.Failure("TenantId claim is missing.");

            var branches = await _branchRepository.GetBranchsByTenantIdAsync(
                tenantId.Value,
                cancellationToken);

            var branchDto =_mapper.Map<List<BranchDto>>(branches);

            return Result<IReadOnlyList<BranchDto>>.Success(branchDto);
        }
    }
}
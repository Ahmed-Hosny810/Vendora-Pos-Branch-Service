using AutoMapper;
using MediatR;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Queries.GetByIdQuery
{
    public class GetBranchByIdQuery : IRequest<Result<BranchDto>>
    {
        public Guid BranchId { get; set; }
    }

    public class GetBranchByIdQueryHandler
        : IRequestHandler<GetBranchByIdQuery, Result<BranchDto>>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public GetBranchByIdQueryHandler(
            IBranchRepositoryAsync branchRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _branchRepository = branchRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<Result<BranchDto>> Handle(
            GetBranchByIdQuery request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<BranchDto>.Failure("TenantId claim is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                tenantId.Value,
                request.BranchId,
                cancellationToken);

            if (branch == null)
                return Result<BranchDto>.Failure($"Branch with Id {request.BranchId} not found.");

            var result = _mapper.Map<BranchDto>(branch);
            
            return Result<BranchDto>.Success(result);
        }
    }
}

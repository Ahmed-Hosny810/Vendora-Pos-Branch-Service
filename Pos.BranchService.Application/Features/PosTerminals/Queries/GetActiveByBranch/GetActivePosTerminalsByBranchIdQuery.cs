using AutoMapper;
using MediatR;
using Pos.BranchService.Application.Features.PosTerminals.DTOS;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.Queries.GetActiveByBranch
{
    public class GetActivePosTerminalsByBranchIdQuery: IRequest<Result<IReadOnlyList<PosTerminalDto>>>
    {
        public Guid BranchId { get; set; }
    }

    public class GetActivePosTerminalsByBranchIdQueryHandler: IRequestHandler<GetActivePosTerminalsByBranchIdQuery, Result<IReadOnlyList<PosTerminalDto>>>
    {
        private readonly IPosTerminalRepositoryAsync _posTerminalRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public GetActivePosTerminalsByBranchIdQueryHandler(
            IPosTerminalRepositoryAsync posTerminalRepository,
            IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _posTerminalRepository = posTerminalRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<Result<IReadOnlyList<PosTerminalDto>>> Handle(
            GetActivePosTerminalsByBranchIdQuery request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<IReadOnlyList<PosTerminalDto>>.Failure("TenantId claim is missing.");

            var terminals = await _posTerminalRepository.GetActiveByBranchIdAsync(
                tenantId.Value,
                request.BranchId,
                cancellationToken);

            var result = _mapper.Map<IReadOnlyList<PosTerminalDto>>(terminals);

            return Result<IReadOnlyList<PosTerminalDto>>.Success(result);
        }
    }
}

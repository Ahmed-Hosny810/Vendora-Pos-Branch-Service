using AutoMapper;
using MediatR;
using Pos.BranchService.Application.Features.PosTerminals.DTOS;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.Queries.GetById
{
    public class GetPosTerminalByIdQuery : IRequest<Result<PosTerminalDto>>
    {
        public Guid BranchId { get; set; }

        public Guid TerminalId { get; set; }
    }

    public class GetPosTerminalByIdQueryHandler
        : IRequestHandler<GetPosTerminalByIdQuery, Result<PosTerminalDto>>
    {
        private readonly IPosTerminalRepositoryAsync _posTerminalRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public GetPosTerminalByIdQueryHandler(
            IPosTerminalRepositoryAsync posTerminalRepository,
            IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _posTerminalRepository = posTerminalRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<Result<PosTerminalDto>> Handle(
            GetPosTerminalByIdQuery request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result<PosTerminalDto>.Failure("TenantId claim is missing.");

            var terminal = await _posTerminalRepository.GetByIdBranchIdAndTenantIdAsync(
                tenantId.Value,
                request.BranchId,
                request.TerminalId,
                cancellationToken);

            if (terminal == null)
                return Result<PosTerminalDto>.Failure($"Terminal with Id {request.TerminalId} not found.");

            var result = _mapper.Map<PosTerminalDto>(terminal);

            return Result<PosTerminalDto>.Success(result);
        }
    }
}

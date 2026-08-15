using MediatR;
using Pos.BranchService.Application.Features.BranchOperatingHours.DTOS;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.BranchOperatingHours.Commands.SetWeeklySchedule
{
    public class SetBranchOperatingHoursCommand : IRequest<Result>
    {
        public Guid BranchId { get; set; }

        public List<BranchOperatingHourItemDto> OperatingHours { get; set; } = new();
    }

    public class SetBranchOperatingHoursCommandHandler
        : IRequestHandler<SetBranchOperatingHoursCommand, Result>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IBranchOperatingHourRepositoryAsync _operatingHourRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;

        public SetBranchOperatingHoursCommandHandler(
            IBranchRepositoryAsync branchRepository,
            IBranchOperatingHourRepositoryAsync operatingHourRepository,
            ICurrentUserService currentUserService,
            IUnitOfWork unitOfWork)
        {
            _branchRepository = branchRepository;
            _operatingHourRepository = operatingHourRepository;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            SetBranchOperatingHoursCommand request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result.Failure("TenantId is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                tenantId.Value,
                request.BranchId,
                cancellationToken);

            if (branch == null)
                return Result.Failure($"Branch with Id {request.BranchId} not found.");

            if (branch.Status != BranchStatuses.Active)
                return Result.Failure("Cannot update operating hours for inactive branch.");

            await _operatingHourRepository.DeleteByBranchIdAsync(
                tenantId.Value,
                request.BranchId,
                cancellationToken);

            foreach (var item in request.OperatingHours)
            {
                var operatingHour = new BranchOperatingHour
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId.Value,
                    BranchId = request.BranchId,
                    DayOfWeek = item.DayOfWeek,
                    IsClosed = item.IsClosed,
                    OpenTime = item.IsClosed ? null : item.OpenTime,
                    CloseTime = item.IsClosed ? null : item.CloseTime
                };

                await _operatingHourRepository.AddAsync(operatingHour);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

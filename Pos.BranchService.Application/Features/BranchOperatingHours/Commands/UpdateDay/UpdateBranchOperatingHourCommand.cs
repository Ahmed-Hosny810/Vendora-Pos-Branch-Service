using MediatR;
using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Application.Interfaces.Services;
using Pos.BranchService.Application.Wrappers;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.BranchOperatingHours.Commands.UpdateDay
{
    public class UpdateBranchOperatingHourCommand : IRequest<Result>
    {
        public Guid BranchId { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? CloseTime { get; set; }

        public bool IsClosed { get; set; }
    }

    public class UpdateBranchOperatingHourCommandHandler:IRequestHandler<UpdateBranchOperatingHourCommand, Result>
    {
        private readonly IBranchRepositoryAsync _branchRepository;
        private readonly IBranchOperatingHourRepositoryAsync _operatingHourRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBranchOperatingHourCommandHandler(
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
            UpdateBranchOperatingHourCommand request,
            CancellationToken cancellationToken)
        {
            var tenantId = _currentUserService.TenantId;

            if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                return Result.Failure("TenantId is missing.");

            var branch = await _branchRepository.GetBranchByIdAndTenantIdAsync(
                request.BranchId,
                tenantId.Value,
                cancellationToken);

            if (branch == null)
                return Result.Failure(
                    $"Branch with Id {request.BranchId} not found.");

            if (branch.Status != BranchStatuses.Active)
                return Result.Failure(
                    "Cannot update operating hours for inactive branch.");

            var operatingHour =
                await _operatingHourRepository.GetByBranchIdAndDayAsync(
                    tenantId.Value,
                    request.BranchId,
                    request.DayOfWeek,
                    cancellationToken);

            if (operatingHour == null)
            {
                operatingHour = new BranchOperatingHour
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId.Value,
                    BranchId = request.BranchId,
                    DayOfWeek = request.DayOfWeek,
                    IsClosed = request.IsClosed,
                    OpenTime = request.IsClosed ? null : request.OpenTime,
                    CloseTime = request.IsClosed ? null : request.CloseTime
                };

                await _operatingHourRepository.AddAsync(operatingHour);
            }
            else
            {
                operatingHour.IsClosed = request.IsClosed;
                operatingHour.OpenTime =
                    request.IsClosed ? null : request.OpenTime;

                operatingHour.CloseTime =
                    request.IsClosed ? null : request.CloseTime;

                _operatingHourRepository.Update(operatingHour);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}

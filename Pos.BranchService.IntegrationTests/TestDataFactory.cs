using Pos.BranchService.Application.Features.Branches.Commands.CreateCommand;
using Pos.BranchService.Application.Features.PosTerminals.Commands.CreateCommand;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.IntegrationTests
{
    public static class TestDataFactory
    {
        public static readonly Guid TenantId =
            Guid.Parse("11111111-1111-1111-1111-111111111111");

        public static readonly Guid OtherTenantId =
            Guid.Parse("22222222-2222-2222-2222-222222222222");

        public static readonly Guid UserId =
            Guid.Parse("33333333-3333-3333-3333-333333333333");

        public static Branch CreateBranch(
            Guid? tenantId = null,
            string code = "MAIN",
            bool isMain = false,
            string status = BranchStatuses.Active)
        {
            return new Branch
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId ?? TenantId,
                Code = code,
                NameAr = "فرع اختبار",
                NameEn = "Test Branch",
                Address = "Test Address",
                City = "Cairo",
                Phone = "+201000000000",
                IsMain = isMain,
                Status = status,
                ReceiptHeader = "Vendora POS",
                AllowNegativeStock = false,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static PosTerminal CreatePosTerminal(
            Guid branchId,
            Guid? tenantId = null,
            string deviceCode = "POS-001",
            string status = PosTerminalStatuses.Active)
        {
            return new PosTerminal
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId ?? TenantId,
                BranchId = branchId,
                Name = "Test POS Terminal",
                DeviceCode = deviceCode,
                Status = status
            };
        }

        public static BranchOperatingHour CreateOperatingHour(
            Guid branchId,
            DayOfWeek dayOfWeek = DayOfWeek.Monday,
            Guid? tenantId = null)
        {
            return new BranchOperatingHour
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId ?? TenantId,
                BranchId = branchId,
                DayOfWeek = dayOfWeek,
                OpenTime = new TimeOnly(9, 0),
                CloseTime = new TimeOnly(17, 0),
                IsClosed = false
            };
        }
    }
}

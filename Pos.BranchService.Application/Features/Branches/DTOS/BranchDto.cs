
using Pos.BranchService.Domain.Constants;

namespace Pos.BranchService.Application.Features.Branches.DTOS
{
    public class BranchDto
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public string Code { get; set; } = null!;

        public string? NameAr { get; set; }

        public string NameEn { get; set; } = null!;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Phone { get; set; }

        public bool IsMain { get; set; }

        public string Status { get; set; } = BranchStatuses.Active;

        public string? ReceiptHeader { get; set; }

        public bool AllowNegativeStock { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

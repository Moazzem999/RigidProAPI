using RigidProAPI.Dtos.Common;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface IDropdownService
    {
        Task<Result<List<DropdownDto>>> GetAllMaritalStatus();
        Task<Result<List<DropdownDto>>> GetAllReligion();
        Task<Result<List<DropdownDto>>> GetAllTaskStatus();
        Task<Result<List<DropdownDto>>> GetAllSupportTicketStatus();
        Task<Result<List<DropdownDto>>> GetAllAttendanceStatus();
    }
}

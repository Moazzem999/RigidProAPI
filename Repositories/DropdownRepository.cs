using RigidProAPI.Dtos.Common;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Utilities;
using TaskStatus = RigidProAPI.Shared.Enum.TaskStatus;

namespace RigidProAPI.Repositories
{
    public class DropdownRepository : IDropdownRepository
    {
        public async Task<Result<List<DropdownDto>>> GetAllMaritalStatus()
        {
            return await GetEnumDropdownAsync<MaritalStatus>();
        }

        public async Task<Result<List<DropdownDto>>> GetAllReligion()
        {
            return await GetEnumDropdownAsync<Religion>();
        }

        public async Task<Result<List<DropdownDto>>> GetAllTaskStatus()
        {
            return await GetEnumDropdownAsync<TaskStatus>();
        }

        public async Task<Result<List<DropdownDto>>> GetAllSupportTicketStatus()
        {
            return await GetEnumDropdownAsync<SupportTicketStatus>();
        }

        public async Task<Result<List<DropdownDto>>> GetAllAttendanceStatus()
        {
            return await GetEnumDropdownAsync<AttendanceStatus>();
        }

        private static async Task<Result<List<DropdownDto>>> GetEnumDropdownAsync<TEnum>()
            where TEnum : struct, System.Enum
        {
            var data = Enum.GetValues<TEnum>()
                .Select(x => new DropdownDto
                {
                    Id = Convert.ToInt32(x),
                    Name = x.GetEnumDescription()
                })
                .ToList();

            return await Result<List<DropdownDto>>.SuccessAsync("", data);
        }
    }
}

using RigidProAPI.Dtos.Attendance;
using RigidProAPI.Dtos.Common;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<Result<List<AttendanceMappingProfileResponseDto>>> GetMappingProfiles();
        Task<Result<long>> CreateMappingProfile(AttendanceMappingProfileRequestDto dto);
        Task<Result<AttendanceMappingProfileResponseDto>> UpdateMappingProfile(AttendanceMappingProfileRequestDto dto);
        Task<Result<bool>> DeleteMappingProfile(long id);

        Task<Result<AttendanceImportPreviewResponseDto>> PreviewImport(AttendanceImportPreviewRequestDto dto);
        Task<Result<AttendanceImportResultDto>> ImportAttendance(AttendanceImportRequestDto dto);

        Task<Result<PagedResult<DailyAttendanceResponseDto>>> GetDailyAttendance(DailyAttendanceSearchDto searchDto);
        Task<Result<DailyAttendanceResponseDto>> OverrideDailyAttendance(long id, DailyAttendanceOverrideDto dto);
        Task<Result<PagedResult<AttendanceLogResponseDto>>> GetLogs(AttendanceLogSearchDto searchDto);
        Task<Result<PagedResult<AttendanceImportBatchResponseDto>>> GetImportBatches(PaginationDto pagination);
    }
}

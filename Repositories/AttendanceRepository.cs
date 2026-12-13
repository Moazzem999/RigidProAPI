using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.Attendance;
using RigidProAPI.Dtos.Common;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;
using RigidProAPI.Shared.Utilities;

namespace RigidProAPI.Repositories
{
    public class AttendanceRepository(AppDbContext context) : IAttendanceRepository
    {
        private readonly AppDbContext context = context;

        public async Task<Result<List<AttendanceMappingProfileResponseDto>>> GetMappingProfiles()
        {
            var data = await context.AttendanceMappingProfiles.AsNoTracking()
                .Where(x => x.Status == Status.Active)
                .OrderBy(x => x.ProfileName)
                .ToListAsync();

            return await Result<List<AttendanceMappingProfileResponseDto>>.SuccessAsync(
                "Mapping profiles retrieved successfully.",
                data.Select(MapProfileToDto).ToList());
        }

        public async Task<Result<long>> CreateMappingProfile(AttendanceMappingProfileRequestDto dto)
        {
            var validation = ValidateMappingProfile(dto);
            if (validation != null)
            {
                return await Result<long>.BadRequestAsync(validation);
            }

            var profileName = dto.ProfileName.Trim();
            var exists = await context.AttendanceMappingProfiles.AsNoTracking()
                .AnyAsync(x => x.ProfileName == profileName && x.Status == Status.Active);

            if (exists)
            {
                return await Result<long>.RecordAlreadyExistAsync("A mapping profile with this name already exists.");
            }

            var entity = new AttendanceMappingProfileEntity
            {
                ProfileName = profileName,
                EmployeeCodeColumn = dto.EmployeeCodeColumn.Trim(),
                PunchDateTimeColumn = dto.PunchDateTimeColumn?.Trim(),
                PunchDateColumn = dto.PunchDateColumn?.Trim(),
                PunchTimeColumn = dto.PunchTimeColumn?.Trim(),
                DateTimeFormat = dto.DateTimeFormat?.Trim(),
                HeaderRowIndex = dto.HeaderRowIndex < 1 ? 1 : dto.HeaderRowIndex
            };

            context.AttendanceMappingProfiles.Add(entity);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("Mapping profile created successfully.", entity.Id);
        }

        public async Task<Result<AttendanceMappingProfileResponseDto>> UpdateMappingProfile(AttendanceMappingProfileRequestDto dto)
        {
            if (dto.Id <= 0)
            {
                return await Result<AttendanceMappingProfileResponseDto>.BadRequestAsync("Valid Profile Id is required.");
            }

            var validation = ValidateMappingProfile(dto);
            if (validation != null)
            {
                return await Result<AttendanceMappingProfileResponseDto>.BadRequestAsync(validation);
            }

            var entity = await context.AttendanceMappingProfiles
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<AttendanceMappingProfileResponseDto>.RecordNotFoundAsync("Mapping profile not found.");
            }

            var profileName = dto.ProfileName.Trim();
            var exists = await context.AttendanceMappingProfiles.AsNoTracking()
                .AnyAsync(x => x.Id != dto.Id && x.ProfileName == profileName && x.Status == Status.Active);

            if (exists)
            {
                return await Result<AttendanceMappingProfileResponseDto>.RecordAlreadyExistAsync("A mapping profile with this name already exists.");
            }

            entity.ProfileName = profileName;
            entity.EmployeeCodeColumn = dto.EmployeeCodeColumn.Trim();
            entity.PunchDateTimeColumn = dto.PunchDateTimeColumn?.Trim();
            entity.PunchDateColumn = dto.PunchDateColumn?.Trim();
            entity.PunchTimeColumn = dto.PunchTimeColumn?.Trim();
            entity.DateTimeFormat = dto.DateTimeFormat?.Trim();
            entity.HeaderRowIndex = dto.HeaderRowIndex < 1 ? 1 : dto.HeaderRowIndex;

            context.AttendanceMappingProfiles.Update(entity);
            await context.SaveChangesAsync();

            return await Result<AttendanceMappingProfileResponseDto>.SuccessAsync("Mapping profile updated successfully.", MapProfileToDto(entity));
        }

        public async Task<Result<bool>> DeleteMappingProfile(long id)
        {
            var entity = await context.AttendanceMappingProfiles
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("Mapping profile not found.");
            }

            entity.Status = Status.Deleted;
            context.AttendanceMappingProfiles.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Mapping profile deleted successfully.", true);
        }

        public async Task<Result<PagedResult<DailyAttendanceResponseDto>>> GetDailyAttendance(DailyAttendanceSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var fromDate = (searchDto.FromDate ?? searchDto.ToDate ?? DateTime.Today).Date;
            var toDate = (searchDto.ToDate ?? searchDto.FromDate ?? DateTime.Today).Date;
            if (fromDate > toDate)
            {
                return await Result<PagedResult<DailyAttendanceResponseDto>>.BadRequestAsync("FromDate cannot be later than ToDate.");
            }

            var empQuery = context.Employees.AsNoTracking()
                .Include(x => x.Shift)
                .Where(x => x.Status == Status.Active);

            if (searchDto.EmployeeId.HasValue)
            {
                empQuery = empQuery.Where(x => x.Id == searchDto.EmployeeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchDto.Search))
            {
                var term = searchDto.Search.Trim();
                empQuery = empQuery.Where(x => x.EmployeeCode.Contains(term) || x.Name.Contains(term));
            }

            var employees = await empQuery
                .OrderBy(x => x.EmployeeCode)
                .ToListAsync();

            if (employees.Count == 0)
            {
                return await Result<PagedResult<DailyAttendanceResponseDto>>.SuccessAsync(
                    "Daily attendance retrieved successfully.",
                    new PagedResult<DailyAttendanceResponseDto>([], 0, pageNumber, pageSize));
            }

            var empIds = employees.Select(x => x.Id).ToList();

            var dailyRecords = await context.DailyAttendances.AsNoTracking()
                .Include(x => x.Shift)
                .Where(x => x.Status == Status.Active &&
                            empIds.Contains(x.EmployeeId) &&
                            x.AttendanceDate >= fromDate &&
                            x.AttendanceDate <= toDate)
                .ToListAsync();

            var dailyMap = dailyRecords.ToDictionary(x => (x.EmployeeId, x.AttendanceDate.Date));

            var defaultShift = await context.Shifts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Status == Status.Active && x.IsDefault);

            var absentStatusName = AttendanceStatus.Absent.GetEnumDescription();
            var allRows = new List<DailyAttendanceResponseDto>();

            for (var date = toDate; date >= fromDate; date = date.AddDays(-1))
            {
                foreach (var emp in employees)
                {
                    DailyAttendanceResponseDto row;

                    if (dailyMap.TryGetValue((emp.Id, date), out var daily))
                    {
                        row = new DailyAttendanceResponseDto
                        {
                            Id = daily.Id,
                            EmployeeId = emp.Id,
                            EmployeeCode = emp.EmployeeCode,
                            EmployeeName = emp.Name,
                            ShiftId = daily.ShiftId,
                            ShiftName = daily.Shift?.Name,
                            AttendanceDate = daily.AttendanceDate,
                            CheckInDateTime = daily.CheckInDateTime,
                            CheckOutDateTime = daily.CheckOutDateTime,
                            TotalPunches = daily.TotalPunches,
                            WorkingHours = daily.WorkingHours,
                            LateMinutes = daily.LateMinutes,
                            EarlyOutMinutes = daily.EarlyOutMinutes,
                            AttendanceStatus = daily.AttendanceStatus,
                            AttendanceStatusName = daily.AttendanceStatus.GetEnumDescription(),
                            IsManualOverride = daily.IsManualOverride,
                            Remarks = daily.Remarks
                        };
                    }
                    else
                    {
                        var shift = emp.Shift ?? defaultShift;
                        row = new DailyAttendanceResponseDto
                        {
                            Id = 0,
                            EmployeeId = emp.Id,
                            EmployeeCode = emp.EmployeeCode,
                            EmployeeName = emp.Name,
                            ShiftId = shift?.Id,
                            ShiftName = shift?.Name,
                            AttendanceDate = date,
                            CheckInDateTime = null,
                            CheckOutDateTime = null,
                            TotalPunches = 0,
                            WorkingHours = null,
                            LateMinutes = 0,
                            EarlyOutMinutes = 0,
                            AttendanceStatus = AttendanceStatus.Absent,
                            AttendanceStatusName = absentStatusName,
                            IsManualOverride = false,
                            Remarks = null
                        };
                    }

                    if (!searchDto.AttendanceStatus.HasValue || row.AttendanceStatus == searchDto.AttendanceStatus.Value)
                    {
                        allRows.Add(row);
                    }
                }
            }

            var totalCount = allRows.Count;
            var pagedItems = allRows
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedResult = new PagedResult<DailyAttendanceResponseDto>(pagedItems, totalCount, pageNumber, pageSize);
            return await Result<PagedResult<DailyAttendanceResponseDto>>.SuccessAsync("Daily attendance retrieved successfully.", pagedResult);
        }

        public async Task<Result<DailyAttendanceResponseDto>> OverrideDailyAttendance(long id, DailyAttendanceOverrideDto dto)
        {
            if (dto.CheckInDateTime.HasValue && dto.CheckOutDateTime.HasValue && dto.CheckOutDateTime < dto.CheckInDateTime)
            {
                return await Result<DailyAttendanceResponseDto>.BadRequestAsync("Check-out time cannot be earlier than check-in time.");
            }

            DailyAttendanceEntity? entity = null;
            EmployeeEntity? employee = null;
            ShiftEntity? shift = null;
            var isNew = false;

            if (id > 0)
            {
                entity = await context.DailyAttendances
                    .Include(x => x.Employee)
                    .Include(x => x.Shift)
                    .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

                if (entity == null)
                {
                    return await Result<DailyAttendanceResponseDto>.RecordNotFoundAsync("Daily attendance record not found.");
                }

                employee = entity.Employee;
                shift = entity.Shift;
            }
            else
            {
                if (!dto.EmployeeId.HasValue || dto.EmployeeId.Value <= 0 || !dto.AttendanceDate.HasValue)
                {
                    return await Result<DailyAttendanceResponseDto>.BadRequestAsync("EmployeeId and AttendanceDate are required when overriding an absent day.");
                }

                var targetDate = dto.AttendanceDate.Value.Date;

                entity = await context.DailyAttendances
                    .Include(x => x.Employee)
                    .Include(x => x.Shift)
                    .FirstOrDefaultAsync(x => x.EmployeeId == dto.EmployeeId.Value &&
                                              x.AttendanceDate == targetDate &&
                                              x.Status == Status.Active);

                if (entity != null)
                {
                    employee = entity.Employee;
                    shift = entity.Shift;
                }
                else
                {
                    employee = await context.Employees.AsNoTracking()
                        .Include(x => x.Shift)
                        .FirstOrDefaultAsync(x => x.Id == dto.EmployeeId.Value && x.Status == Status.Active);

                    if (employee == null)
                    {
                        return await Result<DailyAttendanceResponseDto>.RecordNotFoundAsync("Employee not found.");
                    }

                    shift = employee.Shift ?? await context.Shifts.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Status == Status.Active && x.IsDefault);

                    entity = new DailyAttendanceEntity
                    {
                        EmployeeId = employee.Id,
                        ShiftId = shift?.Id,
                        AttendanceDate = targetDate,
                        TotalPunches = 0
                    };
                    isNew = true;
                }
            }

            entity.CheckInDateTime = dto.CheckInDateTime;
            entity.CheckOutDateTime = dto.CheckOutDateTime;
            entity.AttendanceStatus = dto.AttendanceStatus;
            entity.Remarks = dto.Remarks;
            entity.IsManualOverride = true;
            entity.WorkingHours = (dto.CheckInDateTime.HasValue && dto.CheckOutDateTime.HasValue)
                ? Math.Round((decimal)(dto.CheckOutDateTime.Value - dto.CheckInDateTime.Value).TotalHours, 2)
                : null;

            if (shift != null && dto.CheckInDateTime.HasValue)
            {
                var expectedStart = entity.AttendanceDate.Add(shift.StartTime);
                var graceEnd = expectedStart.AddMinutes(shift.GraceMinutes);
                entity.LateMinutes = dto.CheckInDateTime.Value > graceEnd
                    ? (int)Math.Floor((dto.CheckInDateTime.Value - expectedStart).TotalMinutes)
                    : 0;
            }
            else
            {
                entity.LateMinutes = 0;
            }

            if (shift != null && dto.CheckOutDateTime.HasValue)
            {
                var expectedEnd = shift.IsNightShift
                    ? entity.AttendanceDate.AddDays(1).Add(shift.EndTime)
                    : entity.AttendanceDate.Add(shift.EndTime);
                entity.EarlyOutMinutes = dto.CheckOutDateTime.Value < expectedEnd
                    ? (int)Math.Floor((expectedEnd - dto.CheckOutDateTime.Value).TotalMinutes)
                    : 0;
            }
            else
            {
                entity.EarlyOutMinutes = 0;
            }

            if (isNew)
            {
                context.DailyAttendances.Add(entity);
            }
            else
            {
                context.DailyAttendances.Update(entity);
            }

            await context.SaveChangesAsync();

            return await Result<DailyAttendanceResponseDto>.SuccessAsync("Daily attendance updated successfully.", new DailyAttendanceResponseDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                EmployeeCode = employee?.EmployeeCode ?? string.Empty,
                EmployeeName = employee?.Name ?? string.Empty,
                ShiftId = entity.ShiftId,
                ShiftName = shift?.Name,
                AttendanceDate = entity.AttendanceDate,
                CheckInDateTime = entity.CheckInDateTime,
                CheckOutDateTime = entity.CheckOutDateTime,
                TotalPunches = entity.TotalPunches,
                WorkingHours = entity.WorkingHours,
                LateMinutes = entity.LateMinutes,
                EarlyOutMinutes = entity.EarlyOutMinutes,
                AttendanceStatus = entity.AttendanceStatus,
                AttendanceStatusName = entity.AttendanceStatus.GetEnumDescription(),
                IsManualOverride = entity.IsManualOverride,
                Remarks = entity.Remarks
            });
        }

        public async Task<Result<PagedResult<AttendanceLogResponseDto>>> GetLogs(AttendanceLogSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = context.AttendanceLogs.AsNoTracking()
                .Include(x => x.Employee)
                .Where(x => x.Status == Status.Active);

            if (searchDto.FromDate.HasValue)
            {
                var from = searchDto.FromDate.Value.Date;
                query = query.Where(x => x.LogicalAttendanceDate >= from);
            }

            if (searchDto.ToDate.HasValue)
            {
                var to = searchDto.ToDate.Value.Date;
                query = query.Where(x => x.LogicalAttendanceDate <= to);
            }

            if (searchDto.EmployeeId.HasValue)
            {
                query = query.Where(x => x.EmployeeId == searchDto.EmployeeId.Value);
            }

            if (searchDto.ImportBatchId.HasValue)
            {
                query = query.Where(x => x.ImportBatchId == searchDto.ImportBatchId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.PunchDateTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AttendanceLogResponseDto
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeName = x.Employee != null ? x.Employee.Name : string.Empty,
                    PunchDateTime = x.PunchDateTime,
                    LogicalAttendanceDate = x.LogicalAttendanceDate,
                    ImportBatchId = x.ImportBatchId
                })
                .ToListAsync();

            var pagedResult = new PagedResult<AttendanceLogResponseDto>(items, totalCount, pageNumber, pageSize);
            return await Result<PagedResult<AttendanceLogResponseDto>>.SuccessAsync("Attendance logs retrieved successfully.", pagedResult);
        }

        public async Task<Result<PagedResult<AttendanceImportBatchResponseDto>>> GetImportBatches(PaginationDto pagination)
        {
            var pageNumber = pagination.PageNumber < 1 ? 1 : pagination.PageNumber;
            var pageSize = pagination.PageSize < 1 ? 10 : pagination.PageSize;

            var query = context.AttendanceImportBatches.AsNoTracking()
                .Include(x => x.MappingProfile)
                .Where(x => x.Status == Status.Active);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.CreatedOn)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AttendanceImportBatchResponseDto
                {
                    Id = x.Id,
                    MappingProfileId = x.MappingProfileId,
                    MappingProfileName = x.MappingProfile != null ? x.MappingProfile.ProfileName : null,
                    FileName = x.FileName,
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    TotalRows = x.TotalRows,
                    InsertedLogs = x.InsertedLogs,
                    DuplicateLogsSkipped = x.DuplicateLogsSkipped,
                    UnmatchedRows = x.UnmatchedRows,
                    InvalidRows = x.InvalidRows,
                    ErrorSummaryJson = x.ErrorSummaryJson,
                    CreatedOn = x.CreatedOn
                })
                .ToListAsync();

            var pagedResult = new PagedResult<AttendanceImportBatchResponseDto>(items, totalCount, pageNumber, pageSize);
            return await Result<PagedResult<AttendanceImportBatchResponseDto>>.SuccessAsync("Import batches retrieved successfully.", pagedResult);
        }

        private static string? ValidateMappingProfile(AttendanceMappingProfileRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.ProfileName))
                return "Profile name is required.";
            if (string.IsNullOrWhiteSpace(dto.EmployeeCodeColumn))
                return "EmployeeCodeColumn is required.";
            if (string.IsNullOrWhiteSpace(dto.PunchDateTimeColumn) &&
                (string.IsNullOrWhiteSpace(dto.PunchDateColumn) || string.IsNullOrWhiteSpace(dto.PunchTimeColumn)))
                return "Either PunchDateTimeColumn or both PunchDateColumn and PunchTimeColumn are required.";
            return null;
        }

        private static AttendanceMappingProfileResponseDto MapProfileToDto(AttendanceMappingProfileEntity x)
        {
            return new AttendanceMappingProfileResponseDto
            {
                Id = x.Id,
                ProfileName = x.ProfileName,
                EmployeeCodeColumn = x.EmployeeCodeColumn,
                PunchDateTimeColumn = x.PunchDateTimeColumn,
                PunchDateColumn = x.PunchDateColumn,
                PunchTimeColumn = x.PunchTimeColumn,
                DateTimeFormat = x.DateTimeFormat,
                HeaderRowIndex = x.HeaderRowIndex,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}

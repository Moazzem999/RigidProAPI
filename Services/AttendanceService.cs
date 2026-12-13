using System.Data;
using System.Globalization;
using System.Text;
using System.Text.Json;
using ExcelDataReader;
using Microsoft.EntityFrameworkCore;
using RigidProAPI.Dtos.Attendance;
using RigidProAPI.Dtos.Common;
using RigidProAPI.Entities;
using RigidProAPI.Entities.Context;
using RigidProAPI.Repositories.Interfaces;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Enum;
using RigidProAPI.Shared.Infrastructure;

namespace RigidProAPI.Services
{
    public class AttendanceService(
        IAttendanceRepository attendanceRepository,
        AppDbContext context) : IAttendanceService
    {
        private static readonly string[] AllowedExtensions = [".xlsx", ".xls", ".csv"];

        static AttendanceService()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private readonly IAttendanceRepository attendanceRepository = attendanceRepository;
        private readonly AppDbContext context = context;

        public Task<Result<List<AttendanceMappingProfileResponseDto>>> GetMappingProfiles()
            => attendanceRepository.GetMappingProfiles();

        public Task<Result<long>> CreateMappingProfile(AttendanceMappingProfileRequestDto dto)
            => attendanceRepository.CreateMappingProfile(dto);

        public Task<Result<AttendanceMappingProfileResponseDto>> UpdateMappingProfile(AttendanceMappingProfileRequestDto dto)
            => attendanceRepository.UpdateMappingProfile(dto);

        public Task<Result<bool>> DeleteMappingProfile(long id)
            => attendanceRepository.DeleteMappingProfile(id);

        public Task<Result<PagedResult<DailyAttendanceResponseDto>>> GetDailyAttendance(DailyAttendanceSearchDto searchDto)
            => attendanceRepository.GetDailyAttendance(searchDto);

        public Task<Result<DailyAttendanceResponseDto>> OverrideDailyAttendance(long id, DailyAttendanceOverrideDto dto)
            => attendanceRepository.OverrideDailyAttendance(id, dto);

        public Task<Result<PagedResult<AttendanceLogResponseDto>>> GetLogs(AttendanceLogSearchDto searchDto)
            => attendanceRepository.GetLogs(searchDto);

        public Task<Result<PagedResult<AttendanceImportBatchResponseDto>>> GetImportBatches(PaginationDto pagination)
            => attendanceRepository.GetImportBatches(pagination);

        public async Task<Result<AttendanceImportPreviewResponseDto>> PreviewImport(AttendanceImportPreviewRequestDto dto)
        {
            if (dto?.File == null || dto.File.Length == 0)
            {
                return await Result<AttendanceImportPreviewResponseDto>.BadRequestAsync("Please upload a valid Excel or CSV file.");
            }

            var ext = Path.GetExtension(dto.File.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                return await Result<AttendanceImportPreviewResponseDto>.BadRequestAsync("Unsupported file type. Allowed: .xlsx, .xls, .csv");
            }

            using var stream = dto.File.OpenReadStream();
            using var dataSet = ReadAsDataSet(stream, ext);

            if (dataSet.Tables.Count == 0)
            {
                return await Result<AttendanceImportPreviewResponseDto>.BadRequestAsync("The uploaded file contains no sheets.");
            }

            var sheets = dataSet.Tables.Cast<DataTable>().Select(t => t.TableName).ToList();
            var table = !string.IsNullOrWhiteSpace(dto.SheetName) && dataSet.Tables.Contains(dto.SheetName)
                ? dataSet.Tables[dto.SheetName]!
                : dataSet.Tables[0];

            var headerIdx = Math.Max(0, (dto.HeaderRowIndex < 1 ? 1 : dto.HeaderRowIndex) - 1);
            if (headerIdx >= table.Rows.Count)
            {
                return await Result<AttendanceImportPreviewResponseDto>.BadRequestAsync("Header row index exceeds total rows in the sheet.");
            }

            var headers = ExtractHeaders(table.Rows[headerIdx]);
            var sampleRows = new List<Dictionary<string, string?>>();

            for (var r = headerIdx + 1; r < table.Rows.Count && sampleRows.Count < 5; r++)
            {
                var row = table.Rows[r];
                var dict = new Dictionary<string, string?>();
                var hasAnyValue = false;

                for (var c = 0; c < headers.Count; c++)
                {
                    var val = row[c]?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(val)) hasAnyValue = true;
                    dict[headers[c]] = val;
                }

                if (hasAnyValue) sampleRows.Add(dict);
            }

            return await Result<AttendanceImportPreviewResponseDto>.SuccessAsync(
                "File preview generated successfully.",
                new AttendanceImportPreviewResponseDto
                {
                    Sheets = sheets,
                    Headers = headers,
                    SampleRows = sampleRows
                });
        }

        public async Task<Result<AttendanceImportResultDto>> ImportAttendance(AttendanceImportRequestDto dto)
        {
            if (dto?.File == null || dto.File.Length == 0)
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync("Please upload a valid Excel or CSV file.");
            }

            var ext = Path.GetExtension(dto.File.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync("Unsupported file type. Allowed: .xlsx, .xls, .csv");
            }

            var mappingResult = await ResolveMappingAsync(dto);
            if (!mappingResult.Succeeded || mappingResult.Data == null)
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync(mappingResult.Message);
            }

            var mapping = mappingResult.Data;

            using var stream = dto.File.OpenReadStream();
            using var dataSet = ReadAsDataSet(stream, ext);

            if (dataSet.Tables.Count == 0)
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync("The uploaded file contains no sheets.");
            }

            var table = !string.IsNullOrWhiteSpace(dto.SheetName) && dataSet.Tables.Contains(dto.SheetName)
                ? dataSet.Tables[dto.SheetName]!
                : dataSet.Tables[0];

            var headerIdx = Math.Max(0, mapping.HeaderRowIndex - 1);
            if (headerIdx >= table.Rows.Count)
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync("Header row index exceeds total rows in the sheet.");
            }

            var headers = ExtractHeaders(table.Rows[headerIdx]);
            var empColIdx = FindColumnIndex(headers, mapping.EmployeeCodeColumn);
            if (empColIdx < 0)
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync($"Column '{mapping.EmployeeCodeColumn}' not found in file.");
            }

            var dtColIdx = !string.IsNullOrWhiteSpace(mapping.PunchDateTimeColumn)
                ? FindColumnIndex(headers, mapping.PunchDateTimeColumn)
                : -1;
            var dateColIdx = !string.IsNullOrWhiteSpace(mapping.PunchDateColumn)
                ? FindColumnIndex(headers, mapping.PunchDateColumn)
                : -1;
            var timeColIdx = !string.IsNullOrWhiteSpace(mapping.PunchTimeColumn)
                ? FindColumnIndex(headers, mapping.PunchTimeColumn)
                : -1;

            if (dtColIdx < 0 && (dateColIdx < 0 || timeColIdx < 0))
            {
                return await Result<AttendanceImportResultDto>.BadRequestAsync(
                    "Mapped PunchDateTime column or PunchDate + PunchTime columns were not found in file.");
            }

            var employees = await context.Employees.AsNoTracking()
                .Where(x => x.Status == Status.Active)
                .Select(x => new { x.Id, x.EmployeeCode, x.ShiftId })
                .ToListAsync();

            var employeeLookup = employees
                .GroupBy(x => x.EmployeeCode.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var shifts = await context.Shifts.AsNoTracking()
                .Where(x => x.Status == Status.Active)
                .ToListAsync();

            var shiftLookup = shifts.ToDictionary(x => x.Id);
            var defaultShift = shifts.FirstOrDefault(x => x.IsDefault);

            var parsedPunches = new List<(long EmployeeId, string EmployeeCode, DateTime PunchDateTime, DateTime LogicalDate)>();
            var unmatchedMap = new Dictionary<string, UnmatchedEmployeeReportDto>(StringComparer.OrdinalIgnoreCase);

            var totalRows = 0;
            var invalidRows = 0;
            var unmatchedRows = 0;

            for (var r = headerIdx + 1; r < table.Rows.Count; r++)
            {
                var row = table.Rows[r];
                var rowNumber = r + 1;

                var empCode = row[empColIdx]?.ToString()?.Trim();
                var rawDt = dtColIdx >= 0 ? row[dtColIdx] : null;
                var rawDate = dateColIdx >= 0 ? row[dateColIdx] : null;
                var rawTime = timeColIdx >= 0 ? row[timeColIdx] : null;

                if (string.IsNullOrWhiteSpace(empCode) && rawDt == null && rawDate == null && rawTime == null)
                {
                    continue;
                }

                totalRows++;

                if (string.IsNullOrWhiteSpace(empCode))
                {
                    invalidRows++;
                    continue;
                }

                if (!TryParsePunchDateTime(dtColIdx >= 0, rawDt, rawDate, rawTime, mapping.DateTimeFormat, out var punchDateTime))
                {
                    invalidRows++;
                    continue;
                }

                if (!employeeLookup.TryGetValue(empCode, out var emp))
                {
                    unmatchedRows++;
                    if (!unmatchedMap.TryGetValue(empCode, out var report))
                    {
                        report = new UnmatchedEmployeeReportDto { EmployeeCode = empCode };
                        unmatchedMap[empCode] = report;
                    }
                    report.PunchCount++;
                    report.RowNumbers.Add(rowNumber);
                    continue;
                }

                var empShift = (emp.ShiftId.HasValue && shiftLookup.TryGetValue(emp.ShiftId.Value, out var s))
                    ? s
                    : defaultShift;

                var logicalDate = ComputeLogicalAttendanceDate(punchDateTime, empShift);
                parsedPunches.Add((emp.Id, emp.EmployeeCode, punchDateTime, logicalDate));
            }

            // Deduplicate within the uploaded file itself
            var distinctFilePunches = parsedPunches
                .GroupBy(x => new { x.EmployeeId, x.PunchDateTime })
                .Select(g => g.First())
                .ToList();

            var duplicateLogsSkipped = parsedPunches.Count - distinctFilePunches.Count;

            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var fromDate = distinctFilePunches.Count > 0 ? distinctFilePunches.Min(x => x.LogicalDate) : (DateTime?)null;
                var toDate = distinctFilePunches.Count > 0 ? distinctFilePunches.Max(x => x.LogicalDate) : (DateTime?)null;

                var unmatchedList = unmatchedMap.Values.OrderBy(x => x.EmployeeCode).ToList();

                var batch = new AttendanceImportBatchEntity
                {
                    MappingProfileId = dto.MappingProfileId,
                    FileName = dto.File.FileName,
                    FromDate = fromDate,
                    ToDate = toDate,
                    TotalRows = totalRows,
                    UnmatchedRows = unmatchedRows,
                    InvalidRows = invalidRows,
                    ErrorSummaryJson = unmatchedList.Count > 0 ? JsonSerializer.Serialize(unmatchedList) : null
                };

                context.AttendanceImportBatches.Add(batch);
                await context.SaveChangesAsync();

                var newLogs = new List<AttendanceLogEntity>();
                if (distinctFilePunches.Count > 0)
                {
                    var minPunch = distinctFilePunches.Min(x => x.PunchDateTime);
                    var maxPunch = distinctFilePunches.Max(x => x.PunchDateTime);
                    var empIds = distinctFilePunches.Select(x => x.EmployeeId).Distinct().ToList();

                    var existingKeys = await context.AttendanceLogs.AsNoTracking()
                        .Where(x => x.Status == Status.Active &&
                                    empIds.Contains(x.EmployeeId) &&
                                    x.PunchDateTime >= minPunch &&
                                    x.PunchDateTime <= maxPunch)
                        .Select(x => new { x.EmployeeId, x.PunchDateTime })
                        .ToListAsync();

                    var existingSet = existingKeys
                        .Select(x => (x.EmployeeId, x.PunchDateTime))
                        .ToHashSet();

                    foreach (var punch in distinctFilePunches)
                    {
                        if (existingSet.Contains((punch.EmployeeId, punch.PunchDateTime)))
                        {
                            duplicateLogsSkipped++;
                            continue;
                        }

                        newLogs.Add(new AttendanceLogEntity
                        {
                            EmployeeId = punch.EmployeeId,
                            EmployeeCode = punch.EmployeeCode,
                            PunchDateTime = punch.PunchDateTime,
                            LogicalAttendanceDate = punch.LogicalDate,
                            ImportBatchId = batch.Id
                        });
                    }

                    if (newLogs.Count > 0)
                    {
                        context.AttendanceLogs.AddRange(newLogs);
                        await context.SaveChangesAsync();
                    }
                }

                batch.InsertedLogs = newLogs.Count;
                batch.DuplicateLogsSkipped = duplicateLogsSkipped;
                context.AttendanceImportBatches.Update(batch);
                await context.SaveChangesAsync();

                if (newLogs.Count > 0)
                {
                    var affectedPairs = newLogs
                        .Select(x => (x.EmployeeId, x.LogicalAttendanceDate))
                        .Distinct()
                        .ToList();

                    await RecomputeDailyAttendanceAsync(affectedPairs, employeeLookup.Values.ToDictionary(x => x.Id, x => x.ShiftId), shiftLookup, defaultShift);
                }

                await transaction.CommitAsync();

                return await Result<AttendanceImportResultDto>.SuccessAsync(
                    "Attendance imported successfully.",
                    new AttendanceImportResultDto
                    {
                        BatchId = batch.Id,
                        FileName = batch.FileName,
                        FromDate = batch.FromDate,
                        ToDate = batch.ToDate,
                        TotalRows = batch.TotalRows,
                        InsertedLogs = batch.InsertedLogs,
                        DuplicateLogsSkipped = batch.DuplicateLogsSkipped,
                        UnmatchedRows = batch.UnmatchedRows,
                        InvalidRows = batch.InvalidRows,
                        UnmatchedEmployees = unmatchedList
                    });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return await Result<AttendanceImportResultDto>.ErrorAsync($"Failed to import attendance: {ex.Message}", StatusCodes.Status500InternalServerError, ex);
            }
        }

        private async Task RecomputeDailyAttendanceAsync(
            List<(long EmployeeId, DateTime LogicalDate)> affectedPairs,
            Dictionary<long, long?> employeeShiftIds,
            Dictionary<long, ShiftEntity> shiftLookup,
            ShiftEntity? defaultShift)
        {
            var empIds = affectedPairs.Select(x => x.EmployeeId).Distinct().ToList();
            var minDate = affectedPairs.Min(x => x.LogicalDate);
            var maxDate = affectedPairs.Max(x => x.LogicalDate);
            var affectedSet = affectedPairs.ToHashSet();

            var allLogs = await context.AttendanceLogs.AsNoTracking()
                .Where(x => x.Status == Status.Active &&
                            empIds.Contains(x.EmployeeId) &&
                            x.LogicalAttendanceDate >= minDate &&
                            x.LogicalAttendanceDate <= maxDate)
                .ToListAsync();

            var existingDaily = await context.DailyAttendances
                .Where(x => x.Status == Status.Active &&
                            empIds.Contains(x.EmployeeId) &&
                            x.AttendanceDate >= minDate &&
                            x.AttendanceDate <= maxDate)
                .ToListAsync();

            var dailyMap = existingDaily.ToDictionary(x => (x.EmployeeId, x.AttendanceDate));
            var logsByPair = allLogs
                .Where(x => affectedSet.Contains((x.EmployeeId, x.LogicalAttendanceDate)))
                .GroupBy(x => (x.EmployeeId, x.LogicalAttendanceDate));

            foreach (var group in logsByPair)
            {
                var (employeeId, attendanceDate) = group.Key;
                if (dailyMap.TryGetValue((employeeId, attendanceDate), out var existing) && existing.IsManualOverride)
                {
                    continue;
                }

                var punches = group.Select(x => x.PunchDateTime).OrderBy(x => x).ToList();
                var checkIn = punches.First();
                DateTime? checkOut = punches.Count > 1 ? punches.Last() : null;

                ShiftEntity? shift = null;
                if (employeeShiftIds.TryGetValue(employeeId, out var shiftId) && shiftId.HasValue && shiftLookup.TryGetValue(shiftId.Value, out var s))
                {
                    shift = s;
                }
                else
                {
                    shift = defaultShift;
                }

                decimal? workingHours = checkOut.HasValue
                    ? Math.Round((decimal)(checkOut.Value - checkIn).TotalHours, 2)
                    : null;

                var lateMinutes = 0;
                var earlyOutMinutes = 0;
                AttendanceStatus status;

                if (!checkOut.HasValue)
                {
                    status = AttendanceStatus.Incomplete;
                }
                else if (shift != null)
                {
                    var expectedStart = attendanceDate.Add(shift.StartTime);
                    var graceEnd = expectedStart.AddMinutes(shift.GraceMinutes);
                    if (checkIn > graceEnd)
                    {
                        lateMinutes = (int)Math.Floor((checkIn - expectedStart).TotalMinutes);
                    }

                    var expectedEnd = shift.IsNightShift
                        ? attendanceDate.AddDays(1).Add(shift.EndTime)
                        : attendanceDate.Add(shift.EndTime);

                    if (checkOut.Value < expectedEnd)
                    {
                        earlyOutMinutes = (int)Math.Floor((expectedEnd - checkOut.Value).TotalMinutes);
                    }

                    var workedMinutes = (checkOut.Value - checkIn).TotalMinutes;
                    if (shift.HalfDayThresholdMinutes.HasValue && workedMinutes < shift.HalfDayThresholdMinutes.Value)
                    {
                        status = AttendanceStatus.HalfDay;
                    }
                    else if (lateMinutes > 0)
                    {
                        status = AttendanceStatus.Late;
                    }
                    else
                    {
                        status = AttendanceStatus.Present;
                    }
                }
                else
                {
                    status = AttendanceStatus.Present;
                }

                if (existing != null)
                {
                    existing.ShiftId = shift?.Id;
                    existing.CheckInDateTime = checkIn;
                    existing.CheckOutDateTime = checkOut;
                    existing.TotalPunches = punches.Count;
                    existing.WorkingHours = workingHours;
                    existing.LateMinutes = lateMinutes;
                    existing.EarlyOutMinutes = earlyOutMinutes;
                    existing.AttendanceStatus = status;
                    context.DailyAttendances.Update(existing);
                }
                else
                {
                    context.DailyAttendances.Add(new DailyAttendanceEntity
                    {
                        EmployeeId = employeeId,
                        ShiftId = shift?.Id,
                        AttendanceDate = attendanceDate,
                        CheckInDateTime = checkIn,
                        CheckOutDateTime = checkOut,
                        TotalPunches = punches.Count,
                        WorkingHours = workingHours,
                        LateMinutes = lateMinutes,
                        EarlyOutMinutes = earlyOutMinutes,
                        AttendanceStatus = status
                    });
                }
            }

            await context.SaveChangesAsync();
        }

        private async Task<Result<AttendanceMappingProfileRequestDto>> ResolveMappingAsync(AttendanceImportRequestDto dto)
        {
            if (dto.MappingProfileId.HasValue && dto.MappingProfileId.Value > 0)
            {
                var profile = await context.AttendanceMappingProfiles.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == dto.MappingProfileId.Value && x.Status == Status.Active);

                if (profile == null)
                {
                    return await Result<AttendanceMappingProfileRequestDto>.BadRequestAsync("Selected mapping profile was not found.");
                }

                return await Result<AttendanceMappingProfileRequestDto>.SuccessAsync("OK", new AttendanceMappingProfileRequestDto
                {
                    EmployeeCodeColumn = profile.EmployeeCodeColumn,
                    PunchDateTimeColumn = profile.PunchDateTimeColumn,
                    PunchDateColumn = profile.PunchDateColumn,
                    PunchTimeColumn = profile.PunchTimeColumn,
                    DateTimeFormat = profile.DateTimeFormat,
                    HeaderRowIndex = profile.HeaderRowIndex
                });
            }

            if (string.IsNullOrWhiteSpace(dto.EmployeeCodeColumn))
            {
                return await Result<AttendanceMappingProfileRequestDto>.BadRequestAsync("EmployeeCodeColumn or MappingProfileId is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.PunchDateTimeColumn) &&
                (string.IsNullOrWhiteSpace(dto.PunchDateColumn) || string.IsNullOrWhiteSpace(dto.PunchTimeColumn)))
            {
                return await Result<AttendanceMappingProfileRequestDto>.BadRequestAsync(
                    "Provide PunchDateTimeColumn or both PunchDateColumn and PunchTimeColumn.");
            }

            return await Result<AttendanceMappingProfileRequestDto>.SuccessAsync("OK", new AttendanceMappingProfileRequestDto
            {
                EmployeeCodeColumn = dto.EmployeeCodeColumn.Trim(),
                PunchDateTimeColumn = dto.PunchDateTimeColumn?.Trim(),
                PunchDateColumn = dto.PunchDateColumn?.Trim(),
                PunchTimeColumn = dto.PunchTimeColumn?.Trim(),
                DateTimeFormat = dto.DateTimeFormat?.Trim(),
                HeaderRowIndex = dto.HeaderRowIndex < 1 ? 1 : dto.HeaderRowIndex
            });
        }

        private static DataSet ReadAsDataSet(Stream stream, string ext)
        {
            using var reader = ext == ".csv"
                ? ExcelReaderFactory.CreateCsvReader(stream)
                : ExcelReaderFactory.CreateReader(stream);

            return reader.AsDataSet(new ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataTableConfiguration
                {
                    UseHeaderRow = false
                }
            });
        }

        private static List<string> ExtractHeaders(DataRow headerRow)
        {
            var headers = new List<string>(headerRow.Table.Columns.Count);
            for (var i = 0; i < headerRow.Table.Columns.Count; i++)
            {
                var raw = headerRow[i]?.ToString()?.Trim();
                headers.Add(string.IsNullOrWhiteSpace(raw) ? $"Column{i + 1}" : raw);
            }
            return headers;
        }

        private static int FindColumnIndex(List<string> headers, string columnName)
        {
            for (var i = 0; i < headers.Count; i++)
            {
                if (string.Equals(headers[i], columnName, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private static DateTime ComputeLogicalAttendanceDate(DateTime punchDateTime, ShiftEntity? shift)
        {
            if (shift != null && shift.IsNightShift)
            {
                var cutoff = shift.DayCutoffTime ?? new TimeSpan(12, 0, 0);
                if (punchDateTime.TimeOfDay < cutoff)
                {
                    return punchDateTime.Date.AddDays(-1);
                }
            }
            return punchDateTime.Date;
        }

        private static bool TryParsePunchDateTime(
            bool useSingleColumn,
            object? rawDt,
            object? rawDate,
            object? rawTime,
            string? format,
            out DateTime result)
        {
            result = default;

            if (useSingleColumn)
            {
                return TryParseDateTimeValue(rawDt, format, out result);
            }

            if (!TryParseDateTimeValue(rawDate, format, out var datePart))
                return false;

            if (!TryParseTimeValue(rawTime, out var timePart))
                return false;

            result = datePart.Date.Add(timePart);
            return true;
        }

        private static bool TryParseDateTimeValue(object? raw, string? format, out DateTime result)
        {
            result = default;
            if (raw == null || raw == DBNull.Value) return false;

            if (raw is DateTime dt)
            {
                result = dt;
                return true;
            }

            if (raw is double d)
            {
                result = DateTime.FromOADate(d);
                return true;
            }

            var text = raw.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(text)) return false;

            if (!string.IsNullOrWhiteSpace(format) &&
                DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return true;
            }

            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)
                || DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out result);
        }

        private static bool TryParseTimeValue(object? raw, out TimeSpan result)
        {
            result = default;
            if (raw == null || raw == DBNull.Value) return false;

            if (raw is TimeSpan ts)
            {
                result = ts;
                return true;
            }

            if (raw is DateTime dt)
            {
                result = dt.TimeOfDay;
                return true;
            }

            if (raw is double d)
            {
                result = DateTime.FromOADate(d).TimeOfDay;
                return true;
            }

            var text = raw.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(text)) return false;

            if (TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out result))
                return true;

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDt))
            {
                result = parsedDt.TimeOfDay;
                return true;
            }

            return false;
        }
    }
}

using Microsoft.EntityFrameworkCore;
//using TmsApi.Data;
using Microsoft.Extensions.Logging;
using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.Interfaces;

namespace TmsApi.Infrastructure.Services;

public class CourseService(TmsDbContext context, ILogger<CourseService> logger) : ICourseService
{
    public async Task<Course?> GetByCodeAsync(string code, CancellationToken ct = default)
{
    return await context.Courses
        .Include(c => c.Enrollments)
        .FirstOrDefaultAsync(c => c.Code == code, ct);
}
    public async Task<CourseResponseDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        // ⚡ Using .Select(), it only does COUNT(*) without loading the database and returns it as a DTO.
        return await context.Courses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CourseResponseDto(
                c.Id, c.Code, c.Title, c.MaxCapacity, c.Enrollments.Count))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CourseResponseDto> CreateAsync(CreateCourseRequest request, CancellationToken ct)
    {
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            MaxCapacity = request.MaxCapacity
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync(ct);
        logger.LogInformation("Created course {CourseId} ({Code})", course.Id, course.Code);

        // To maintain the DTO structure after it is created, we read it back via GetByIdAsync
        return (await GetByIdAsync(course.Id, ct))!;
    }
    public async Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
    await context.Courses.AsNoTracking().AnyAsync(c => c.Code == code, ct);
    public async Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(PagedRequest request, CancellationToken ct)
    {
        //1. Start with a no-tracking query
        var query = context.Courses.AsNoTracking();
        //2.Apply searching Filter (Case-insensitive using Ilike for Postgresql)
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(c => EF.Functions.ILike(c.Title, $"%{request.Search}")
            || EF.Functions.ILike(c.Code, $"%{request.Search}"));
        }
        //3.Count BEFORE paging (Produces SELECT COUNT(*))
        var totalCount = await query.CountAsync(ct);

        // 4. Apply Sorting (Whitelist columns to prevent SQL injection)
        query = request.OrderBy.ToLower() switch
        {
            "code" => request.Descending ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code),
            "maxcapacity" => request.Descending ? query.OrderByDescending(c => c.MaxCapacity) : query.OrderBy(c => c.MaxCapacity),
            _ => request.Descending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title) // default sorting
        };

        // 5. Paging and Projection (Skip -> Take -> Select)
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CourseResponseDto(c.Id, c.Code, c.Title, c.MaxCapacity, c.Enrollments.Count)) 
            .ToListAsync(ct);

        // 6. Return the wrapped response
        return new PagedResponse<CourseResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    
}
public async Task<IEnumerable<Course>> GetAllAsync(CancellationToken cancellationToken = default)
{
    return await context.Courses
        .Include(c => c.Enrollments) // Enrollments Count 
        .ToListAsync(cancellationToken);
}
    }
